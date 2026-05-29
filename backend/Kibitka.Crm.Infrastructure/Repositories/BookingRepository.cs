using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public BookingRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public Booking? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE id = @id"), connection);
        command.Parameters.AddWithValue("id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildBooking(reader) : null;
    }

    public Booking? FindActiveByUserId(Guid userId, DateTimeOffset now)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE user_id = @user_id AND status = 'Active' AND expires_at > @now ORDER BY created_at DESC LIMIT 1"), connection);
        command.Parameters.AddWithValue("user_id", userId);
        command.Parameters.AddWithValue("now", PostgresReader.ToUtcDateTime(now));

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildBooking(reader) : null;
    }

    public Booking? FindActiveByUserAndCar(Guid userId, Guid carId, DateTimeOffset now)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE user_id = @user_id AND car_id = @car_id AND status = 'Active' AND expires_at > @now ORDER BY created_at DESC LIMIT 1"), connection);
        command.Parameters.AddWithValue("user_id", userId);
        command.Parameters.AddWithValue("car_id", carId);
        command.Parameters.AddWithValue("now", PostgresReader.ToUtcDateTime(now));

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildBooking(reader) : null;
    }

    public IReadOnlyCollection<Booking> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("ORDER BY created_at DESC"), connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var bookings = new List<Booking>();

        while (reader.Read())
        {
            bookings.Add(BuildBooking(reader));
        }

        return bookings;
    }

    public void Add(Booking booking)
    {
        if (booking is null)
            throw new ArgumentNullException(nameof(booking));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            INSERT INTO bookings (
                id, user_id, car_id, status, created_at, expires_at, confirmed_at, cancelled_at, updated_at
            )
            VALUES (
                @id, @user_id, @car_id, @status, @created_at, @expires_at, @confirmed_at, @cancelled_at, @updated_at
            )
            """, connection);
        BindBooking(command, booking);
        command.ExecuteNonQuery();
    }

    public void Update(Booking booking)
    {
        if (booking is null)
            throw new ArgumentNullException(nameof(booking));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            UPDATE bookings
            SET status = @status,
                confirmed_at = @confirmed_at,
                cancelled_at = @cancelled_at,
                updated_at = @updated_at
            WHERE id = @id
            """, connection);
        BindBooking(command, booking);
        command.ExecuteNonQuery();
    }

    private static string BuildSelectSql(string suffix)
    {
        return $"""
            SELECT id, user_id, car_id, status, created_at, expires_at, confirmed_at, cancelled_at, updated_at
            FROM bookings
            {suffix}
            """;
    }

    private static void BindBooking(NpgsqlCommand command, Booking booking)
    {
        command.Parameters.AddWithValue("id", booking.Id);
        command.Parameters.AddWithValue("user_id", booking.UserId);
        command.Parameters.AddWithValue("car_id", booking.CarId);
        command.Parameters.AddWithValue("status", booking.Status.ToString());
        command.Parameters.AddWithValue("created_at", PostgresReader.ToUtcDateTime(booking.CreatedAt));
        command.Parameters.AddWithValue("expires_at", PostgresReader.ToUtcDateTime(booking.ExpiresAt));
        PostgresReader.AddNullableTimestampTz(command, "confirmed_at", booking.ConfirmedAt);
        PostgresReader.AddNullableTimestampTz(command, "cancelled_at", booking.CancelledAt);
        command.Parameters.AddWithValue("updated_at", PostgresReader.ToUtcDateTime(booking.UpdatedAt));
    }

    private static Booking BuildBooking(NpgsqlDataReader reader)
    {
        return Booking.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetGuid(reader, "user_id"),
            PostgresReader.GetGuid(reader, "car_id"),
            PostgresReader.GetEnum<BookingStatus>(reader, "status"),
            PostgresReader.GetDateTimeOffset(reader, "created_at"),
            PostgresReader.GetDateTimeOffset(reader, "expires_at"),
            PostgresReader.GetNullableDateTimeOffset(reader, "confirmed_at"),
            PostgresReader.GetNullableDateTimeOffset(reader, "cancelled_at"),
            PostgresReader.GetDateTimeOffset(reader, "updated_at"));
    }
}
