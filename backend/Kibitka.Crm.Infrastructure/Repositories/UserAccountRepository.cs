using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class UserAccountRepository : IUserAccountRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public UserAccountRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public UserAccount? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            SELECT id, full_name, phone_number, balance, status, active_trip_id
            FROM users
            WHERE id = @id
            """, connection);
        command.Parameters.AddWithValue("id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildUser(reader) : null;
    }

    public UserAccount? FindByPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is empty.", nameof(phoneNumber));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            SELECT id, full_name, phone_number, balance, status, active_trip_id
            FROM users
            WHERE lower(phone_number) = lower(@phone_number)
            """, connection);
        command.Parameters.AddWithValue("phone_number", phoneNumber);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildUser(reader) : null;
    }

    public IReadOnlyCollection<UserAccount> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            SELECT id, full_name, phone_number, balance, status, active_trip_id
            FROM users
            ORDER BY created_at, full_name
            """, connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var users = new List<UserAccount>();

        while (reader.Read())
        {
            users.Add(BuildUser(reader));
        }

        return users;
    }

    public void Update(UserAccount user)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            UPDATE users
            SET full_name = @full_name,
                phone_number = @phone_number,
                balance = @balance,
                status = @status,
                active_trip_id = @active_trip_id
            WHERE id = @id
            """, connection);

        command.Parameters.AddWithValue("id", user.Id);
        command.Parameters.AddWithValue("full_name", user.FullName);
        command.Parameters.AddWithValue("phone_number", user.PhoneNumber);
        command.Parameters.AddWithValue("balance", user.Balance);
        command.Parameters.AddWithValue("status", user.Status.ToString());
        PostgresReader.AddNullableUuid(command, "active_trip_id", user.ActiveTripId);
        command.ExecuteNonQuery();
    }

    private static UserAccount BuildUser(NpgsqlDataReader reader)
    {
        return UserAccount.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetString(reader, "full_name"),
            PostgresReader.GetString(reader, "phone_number"),
            PostgresReader.GetDecimal(reader, "balance"),
            PostgresReader.GetEnum<UserStatus>(reader, "status"),
            PostgresReader.GetNullableGuid(reader, "active_trip_id"));
    }
}
