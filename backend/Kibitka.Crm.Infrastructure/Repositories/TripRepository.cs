using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.ValueObjects;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class TripRepository : ITripRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public TripRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public Trip? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        TripRow? tripRow = FindTripRow(connection, "WHERE id = @id", command => command.Parameters.AddWithValue("id", id));

        if (tripRow is null)
            return null;

        IReadOnlyCollection<RouteCheckpoint> checkpoints = LoadCheckpoints(connection, tripRow.Id);
        return BuildTrip(tripRow, checkpoints);
    }

    public Trip? FindActiveByUserId(Guid userId)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        TripRow? tripRow = FindTripRow(
            connection,
            "WHERE user_id = @user_id AND status = 'InProgress' ORDER BY started_at DESC LIMIT 1",
            command => command.Parameters.AddWithValue("user_id", userId));

        if (tripRow is null)
            return null;

        IReadOnlyCollection<RouteCheckpoint> checkpoints = LoadCheckpoints(connection, tripRow.Id);
        return BuildTrip(tripRow, checkpoints);
    }

    public IReadOnlyCollection<Trip> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildTripSelectSql("ORDER BY started_at DESC"), connection);
        using NpgsqlDataReader reader = command.ExecuteReader();
        var rows = new List<TripRow>();

        while (reader.Read())
        {
            rows.Add(BuildTripRow(reader));
        }

        reader.Close();

        var trips = new List<Trip>();
        foreach (TripRow row in rows)
        {
            trips.Add(BuildTrip(row, LoadCheckpoints(connection, row.Id)));
        }

        return trips;
    }

    public void Add(Trip trip)
    {
        if (trip is null)
            throw new ArgumentNullException(nameof(trip));

        RouteCheckpoint startCheckpoint = trip.RouteCheckpoints.First();

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        Guid tariffId = GetActiveTariffId(connection);

        using var command = new NpgsqlCommand("""
            INSERT INTO trips (
                id, booking_id, user_id, car_id, tariff_id, status, started_at, completed_at,
                start_latitude, start_longitude, finish_latitude, finish_longitude,
                total_distance_km, total_price
            )
            VALUES (
                @id, @booking_id, @user_id, @car_id, @tariff_id, @status, @started_at, @completed_at,
                @start_latitude, @start_longitude, @finish_latitude, @finish_longitude,
                @total_distance_km, @total_price
            )
            """, connection);
        BindTrip(command, trip, tariffId, startCheckpoint);
        command.ExecuteNonQuery();

        UpsertCheckpoints(connection, trip);
    }

    public void Update(Trip trip)
    {
        if (trip is null)
            throw new ArgumentNullException(nameof(trip));

        RouteCheckpoint startCheckpoint = trip.RouteCheckpoints.First();
        RouteCheckpoint? finishCheckpoint = trip.Status is TripStatus.Completed or TripStatus.Cancelled
            ? trip.RouteCheckpoints.LastOrDefault()
            : null;

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        UpsertCheckpoints(connection, trip);

        string statusSetClause = trip.Status is TripStatus.InProgress ? string.Empty : "status = @status,";
        using var command = new NpgsqlCommand($"""
            UPDATE trips
            SET {statusSetClause}
                completed_at = @completed_at,
                start_latitude = @start_latitude,
                start_longitude = @start_longitude,
                finish_latitude = @finish_latitude,
                finish_longitude = @finish_longitude,
                total_distance_km = @total_distance_km,
                total_price = @total_price
            WHERE id = @id
            """, connection);

        Guid tariffId = GetTripTariffId(connection, trip.Id);
        BindTrip(command, trip, tariffId, startCheckpoint, finishCheckpoint);
        command.ExecuteNonQuery();
    }

    private static Trip BuildTrip(TripRow row, IReadOnlyCollection<RouteCheckpoint> checkpoints)
    {
        IReadOnlyCollection<RouteCheckpoint> routeCheckpoints = checkpoints.Count > 0
            ? checkpoints
            : new[] { new RouteCheckpoint(row.StartPoint, row.StartedAt) };

        return Trip.Restore(
            row.Id,
            row.BookingId,
            row.UserId,
            row.CarId,
            row.StartedAt,
            row.CompletedAt,
            row.Status,
            row.TotalPrice,
            row.TotalDistanceKilometers,
            row.StartPoint,
            routeCheckpoints);
    }

    private static TripRow? FindTripRow(NpgsqlConnection connection, string suffix, Action<NpgsqlCommand> bindParameters)
    {
        using var command = new NpgsqlCommand(BuildTripSelectSql(suffix), connection);
        bindParameters(command);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildTripRow(reader) : null;
    }

    private static string BuildTripSelectSql(string suffix)
    {
        return $"""
            SELECT id, booking_id, user_id, car_id, status, started_at, completed_at,
                   start_latitude, start_longitude, total_distance_km, total_price
            FROM trips
            {suffix}
            """;
    }

    private static TripRow BuildTripRow(NpgsqlDataReader reader)
    {
        return new TripRow(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetNullableGuid(reader, "booking_id"),
            PostgresReader.GetGuid(reader, "user_id"),
            PostgresReader.GetGuid(reader, "car_id"),
            PostgresReader.GetEnum<TripStatus>(reader, "status"),
            PostgresReader.GetDateTimeOffset(reader, "started_at"),
            PostgresReader.GetNullableDateTimeOffset(reader, "completed_at"),
            new GeoPoint(PostgresReader.GetDouble(reader, "start_latitude"), PostgresReader.GetDouble(reader, "start_longitude")),
            PostgresReader.GetDouble(reader, "total_distance_km"),
            PostgresReader.GetDecimal(reader, "total_price"));
    }

    private static IReadOnlyCollection<RouteCheckpoint> LoadCheckpoints(NpgsqlConnection connection, Guid tripId)
    {
        using var command = new NpgsqlCommand("""
            SELECT latitude, longitude, timestamp_utc
            FROM trip_checkpoints
            WHERE trip_id = @trip_id
            ORDER BY sequence_index
            """, connection);
        command.Parameters.AddWithValue("trip_id", tripId);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var checkpoints = new List<RouteCheckpoint>();

        while (reader.Read())
        {
            checkpoints.Add(new RouteCheckpoint(
                new GeoPoint(PostgresReader.GetDouble(reader, "latitude"), PostgresReader.GetDouble(reader, "longitude")),
                PostgresReader.GetDateTimeOffset(reader, "timestamp_utc")));
        }

        return checkpoints;
    }

    private static void UpsertCheckpoints(NpgsqlConnection connection, Trip trip)
    {
        int sequenceIndex = 0;

        foreach (RouteCheckpoint checkpoint in trip.RouteCheckpoints)
        {
            using var command = new NpgsqlCommand("""
                INSERT INTO trip_checkpoints (trip_id, sequence_index, latitude, longitude, timestamp_utc)
                VALUES (@trip_id, @sequence_index, @latitude, @longitude, @timestamp_utc)
                ON CONFLICT (trip_id, sequence_index) DO UPDATE
                SET latitude = EXCLUDED.latitude,
                    longitude = EXCLUDED.longitude,
                    timestamp_utc = EXCLUDED.timestamp_utc
                """, connection);
            command.Parameters.AddWithValue("trip_id", trip.Id);
            command.Parameters.AddWithValue("sequence_index", sequenceIndex);
            command.Parameters.AddWithValue("latitude", checkpoint.Position.Latitude);
            command.Parameters.AddWithValue("longitude", checkpoint.Position.Longitude);
            command.Parameters.AddWithValue("timestamp_utc", PostgresReader.ToUtcDateTime(checkpoint.Timestamp));
            command.ExecuteNonQuery();
            sequenceIndex += 1;
        }
    }

    private static void BindTrip(NpgsqlCommand command, Trip trip, Guid tariffId, RouteCheckpoint startCheckpoint, RouteCheckpoint? finishCheckpoint = null)
    {
        command.Parameters.AddWithValue("id", trip.Id);
        PostgresReader.AddNullableUuid(command, "booking_id", trip.BookingId);
        command.Parameters.AddWithValue("user_id", trip.UserId);
        command.Parameters.AddWithValue("car_id", trip.CarId);
        command.Parameters.AddWithValue("tariff_id", tariffId);
        command.Parameters.AddWithValue("status", trip.Status.ToString());
        command.Parameters.AddWithValue("started_at", PostgresReader.ToUtcDateTime(trip.StartedAt));
        PostgresReader.AddNullableTimestampTz(command, "completed_at", trip.CompletedAt);
        command.Parameters.AddWithValue("start_latitude", startCheckpoint.Position.Latitude);
        command.Parameters.AddWithValue("start_longitude", startCheckpoint.Position.Longitude);
        PostgresReader.AddNullableDouble(command, "finish_latitude", finishCheckpoint?.Position.Latitude);
        PostgresReader.AddNullableDouble(command, "finish_longitude", finishCheckpoint?.Position.Longitude);
        command.Parameters.AddWithValue("total_distance_km", trip.TotalDistanceKilometers);
        command.Parameters.AddWithValue("total_price", trip.TotalPrice);
    }

    private static Guid GetActiveTariffId(NpgsqlConnection connection)
    {
        using var command = new NpgsqlCommand("""
            SELECT id
            FROM tariffs
            WHERE is_active
            ORDER BY updated_at DESC
            LIMIT 1
            """, connection);

        object? result = command.ExecuteScalar();

        if (result is Guid tariffId)
            return tariffId;

        throw new InvalidOperationException("Active pricing policy was not found.");
    }

    private static Guid GetTripTariffId(NpgsqlConnection connection, Guid tripId)
    {
        using var command = new NpgsqlCommand("""
            SELECT tariff_id
            FROM trips
            WHERE id = @trip_id
            """, connection);
        command.Parameters.AddWithValue("trip_id", tripId);

        object? result = command.ExecuteScalar();

        if (result is Guid tariffId)
            return tariffId;

        throw new InvalidOperationException("Trip tariff was not found.");
    }

    private sealed record TripRow(
        Guid Id,
        Guid? BookingId,
        Guid UserId,
        Guid CarId,
        TripStatus Status,
        DateTimeOffset StartedAt,
        DateTimeOffset? CompletedAt,
        GeoPoint StartPoint,
        double TotalDistanceKilometers,
        decimal TotalPrice);
}
