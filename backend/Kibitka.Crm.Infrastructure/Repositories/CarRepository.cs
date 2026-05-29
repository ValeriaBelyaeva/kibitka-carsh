using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Domain.ValueObjects;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class CarRepository : ICarRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public CarRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public Car? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildCarSelectSql("WHERE id = @id"), connection);
        command.Parameters.AddWithValue("id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildCar(reader) : null;
    }

    public IReadOnlyCollection<Car> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildCarSelectSql("ORDER BY brand, model, plate_number"), connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var cars = new List<Car>();

        while (reader.Read())
        {
            cars.Add(BuildCar(reader));
        }

        return cars;
    }

    public IReadOnlyCollection<Car> FindAvailableCars()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildCarSelectSql("WHERE status = 'Available' ORDER BY brand, model, plate_number"), connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var cars = new List<Car>();

        while (reader.Read())
        {
            cars.Add(BuildCar(reader));
        }

        return cars;
    }

    public void Add(Car car)
    {
        if (car is null)
            throw new ArgumentNullException(nameof(car));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            INSERT INTO cars (
                id, brand, model, plate_number, accent_color, battery_percent, status,
                latitude, longitude, assigned_user_id, assigned_trip_id, updated_at
            )
            VALUES (
                @id, @brand, @model, @plate_number, @accent_color, @battery_percent, @status,
                @latitude, @longitude, @assigned_user_id, @assigned_trip_id, @updated_at
            )
            """, connection);
        BindCar(command, car);
        command.ExecuteNonQuery();
    }

    public void Update(Car car)
    {
        if (car is null)
            throw new ArgumentNullException(nameof(car));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            UPDATE cars
            SET brand = @brand,
                model = @model,
                plate_number = @plate_number,
                accent_color = @accent_color,
                battery_percent = @battery_percent,
                status = @status,
                latitude = @latitude,
                longitude = @longitude,
                assigned_user_id = @assigned_user_id,
                assigned_trip_id = @assigned_trip_id,
                updated_at = @updated_at
            WHERE id = @id
            """, connection);
        BindCar(command, car);
        command.ExecuteNonQuery();
    }

    private static string BuildCarSelectSql(string suffix)
    {
        return $"""
            SELECT id, brand, model, plate_number, accent_color, battery_percent, status,
                   latitude, longitude, assigned_user_id, assigned_trip_id, updated_at
            FROM cars
            {suffix}
            """;
    }

    private static void BindCar(NpgsqlCommand command, Car car)
    {
        command.Parameters.AddWithValue("id", car.Id);
        command.Parameters.AddWithValue("brand", car.Brand);
        command.Parameters.AddWithValue("model", car.Model);
        command.Parameters.AddWithValue("plate_number", car.PlateNumber);
        command.Parameters.AddWithValue("accent_color", car.AccentColor);
        command.Parameters.AddWithValue("battery_percent", car.BatteryPercent);
        command.Parameters.AddWithValue("status", car.Status.ToString());
        command.Parameters.AddWithValue("latitude", car.Location.Latitude);
        command.Parameters.AddWithValue("longitude", car.Location.Longitude);
        PostgresReader.AddNullableUuid(command, "assigned_user_id", car.AssignedUserId);
        PostgresReader.AddNullableUuid(command, "assigned_trip_id", car.AssignedTripId);
        command.Parameters.AddWithValue("updated_at", PostgresReader.ToUtcDateTime(car.UpdatedAt));
    }

    private static Car BuildCar(NpgsqlDataReader reader)
    {
        return Car.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetString(reader, "brand"),
            PostgresReader.GetString(reader, "model"),
            PostgresReader.GetString(reader, "plate_number"),
            PostgresReader.GetString(reader, "accent_color"),
            PostgresReader.GetInt32(reader, "battery_percent"),
            new GeoPoint(PostgresReader.GetDouble(reader, "latitude"), PostgresReader.GetDouble(reader, "longitude")),
            PostgresReader.GetEnum<CarStatus>(reader, "status"),
            PostgresReader.GetNullableGuid(reader, "assigned_user_id"),
            PostgresReader.GetNullableGuid(reader, "assigned_trip_id"),
            PostgresReader.GetDateTimeOffset(reader, "updated_at"));
    }
}
