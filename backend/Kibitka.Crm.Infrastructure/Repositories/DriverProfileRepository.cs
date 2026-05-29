using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class DriverProfileRepository : IDriverProfileRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public DriverProfileRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public DriverProfile? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE id = @id"), connection);
        command.Parameters.AddWithValue("id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildProfile(reader) : null;
    }

    public DriverProfile? FindByUserId(Guid userId)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE user_id = @user_id"), connection);
        command.Parameters.AddWithValue("user_id", userId);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildProfile(reader) : null;
    }

    public IReadOnlyCollection<DriverProfile> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("ORDER BY created_at, license_number"), connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var profiles = new List<DriverProfile>();

        while (reader.Read())
        {
            profiles.Add(BuildProfile(reader));
        }

        return profiles;
    }

    public void Add(DriverProfile profile)
    {
        if (profile is null)
            throw new ArgumentNullException(nameof(profile));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            INSERT INTO driver_profiles (
                id, user_id, license_number, license_issued_at, license_expires_at,
                status, verified_at, rejection_reason, created_at, updated_at
            )
            VALUES (
                @id, @user_id, @license_number, @license_issued_at, @license_expires_at,
                @status, @verified_at, @rejection_reason, @created_at, @updated_at
            )
            """, connection);
        BindProfile(command, profile);
        command.ExecuteNonQuery();
    }

    public void Update(DriverProfile profile)
    {
        if (profile is null)
            throw new ArgumentNullException(nameof(profile));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            UPDATE driver_profiles
            SET license_number = @license_number,
                license_issued_at = @license_issued_at,
                license_expires_at = @license_expires_at,
                status = @status,
                verified_at = @verified_at,
                rejection_reason = @rejection_reason,
                updated_at = @updated_at
            WHERE id = @id
            """, connection);
        BindProfile(command, profile);
        command.ExecuteNonQuery();
    }

    private static string BuildSelectSql(string suffix)
    {
        return $"""
            SELECT id, user_id, license_number, license_issued_at, license_expires_at,
                   status, verified_at, rejection_reason, created_at, updated_at
            FROM driver_profiles
            {suffix}
            """;
    }

    private static void BindProfile(NpgsqlCommand command, DriverProfile profile)
    {
        command.Parameters.AddWithValue("id", profile.Id);
        command.Parameters.AddWithValue("user_id", profile.UserId);
        command.Parameters.AddWithValue("license_number", profile.LicenseNumber);
        command.Parameters.AddWithValue("license_issued_at", profile.LicenseIssuedAt);
        command.Parameters.AddWithValue("license_expires_at", profile.LicenseExpiresAt);
        command.Parameters.AddWithValue("status", profile.Status.ToString());
        PostgresReader.AddNullableTimestampTz(command, "verified_at", profile.VerifiedAt);
        PostgresReader.AddNullableText(command, "rejection_reason", profile.RejectionReason);
        command.Parameters.AddWithValue("created_at", PostgresReader.ToUtcDateTime(profile.CreatedAt));
        command.Parameters.AddWithValue("updated_at", PostgresReader.ToUtcDateTime(profile.UpdatedAt));
    }

    private static DriverProfile BuildProfile(NpgsqlDataReader reader)
    {
        return DriverProfile.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetGuid(reader, "user_id"),
            PostgresReader.GetString(reader, "license_number"),
            PostgresReader.GetDateOnly(reader, "license_issued_at"),
            PostgresReader.GetDateOnly(reader, "license_expires_at"),
            PostgresReader.GetEnum<DriverProfileStatus>(reader, "status"),
            PostgresReader.GetNullableDateTimeOffset(reader, "verified_at"),
            PostgresReader.GetNullableString(reader, "rejection_reason"),
            PostgresReader.GetDateTimeOffset(reader, "created_at"),
            PostgresReader.GetDateTimeOffset(reader, "updated_at"));
    }
}
