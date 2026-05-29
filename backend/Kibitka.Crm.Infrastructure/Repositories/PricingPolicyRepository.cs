using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class PricingPolicyRepository : IPricingPolicyRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public PricingPolicyRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public PricingPolicy GetCurrent()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            SELECT id, unlock_fee, minute_fee, kilometer_fee, updated_at
            FROM tariffs
            WHERE is_active
            ORDER BY updated_at DESC
            LIMIT 1
            """, connection);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            throw new InvalidOperationException("Active pricing policy was not found.");

        return PricingPolicy.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetDecimal(reader, "unlock_fee"),
            PostgresReader.GetDecimal(reader, "minute_fee"),
            PostgresReader.GetDecimal(reader, "kilometer_fee"),
            PostgresReader.GetDateTimeOffset(reader, "updated_at"));
    }

    public void Update(PricingPolicy pricingPolicy)
    {
        if (pricingPolicy is null)
            throw new ArgumentNullException(nameof(pricingPolicy));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            UPDATE tariffs
            SET unlock_fee = @unlock_fee,
                minute_fee = @minute_fee,
                kilometer_fee = @kilometer_fee,
                updated_at = @updated_at
            WHERE id = @id
            """, connection);
        command.Parameters.AddWithValue("id", pricingPolicy.Id);
        command.Parameters.AddWithValue("unlock_fee", pricingPolicy.UnlockFee);
        command.Parameters.AddWithValue("minute_fee", pricingPolicy.MinuteFee);
        command.Parameters.AddWithValue("kilometer_fee", pricingPolicy.KilometerFee);
        command.Parameters.AddWithValue("updated_at", PostgresReader.ToUtcDateTime(pricingPolicy.UpdatedAt));
        command.ExecuteNonQuery();
    }
}
