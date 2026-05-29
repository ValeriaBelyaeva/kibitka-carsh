using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Domain.Entities;
using Kibitka.Crm.Domain.Enums;
using Kibitka.Crm.Infrastructure.Postgres;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public PaymentRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
    }

    public Payment? FindById(Guid id)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE id = @id"), connection);
        command.Parameters.AddWithValue("id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildPayment(reader) : null;
    }

    public Payment? FindByTripId(Guid tripId)
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("WHERE trip_id = @trip_id"), connection);
        command.Parameters.AddWithValue("trip_id", tripId);

        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? BuildPayment(reader) : null;
    }

    public IReadOnlyCollection<Payment> GetAll()
    {
        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand(BuildSelectSql("ORDER BY created_at DESC"), connection);

        using NpgsqlDataReader reader = command.ExecuteReader();
        var payments = new List<Payment>();

        while (reader.Read())
        {
            payments.Add(BuildPayment(reader));
        }

        return payments;
    }

    public void Add(Payment payment)
    {
        if (payment is null)
            throw new ArgumentNullException(nameof(payment));

        using NpgsqlConnection connection = _dataSource.OpenConnection();
        using var command = new NpgsqlCommand("""
            INSERT INTO payments (
                id, trip_id, user_id, amount, status, payment_method, provider_reference, created_at, captured_at
            )
            VALUES (
                @id, @trip_id, @user_id, @amount, @status, @payment_method, @provider_reference, @created_at, @captured_at
            )
            """, connection);
        BindPayment(command, payment);
        command.ExecuteNonQuery();
    }

    private static string BuildSelectSql(string suffix)
    {
        return $"""
            SELECT id, trip_id, user_id, amount, status, payment_method, provider_reference, created_at, captured_at
            FROM payments
            {suffix}
            """;
    }

    private static void BindPayment(NpgsqlCommand command, Payment payment)
    {
        command.Parameters.AddWithValue("id", payment.Id);
        command.Parameters.AddWithValue("trip_id", payment.TripId);
        command.Parameters.AddWithValue("user_id", payment.UserId);
        command.Parameters.AddWithValue("amount", payment.Amount);
        command.Parameters.AddWithValue("status", payment.Status.ToString());
        command.Parameters.AddWithValue("payment_method", payment.PaymentMethod);
        PostgresReader.AddNullableText(command, "provider_reference", payment.ProviderReference);
        command.Parameters.AddWithValue("created_at", PostgresReader.ToUtcDateTime(payment.CreatedAt));
        PostgresReader.AddNullableTimestampTz(command, "captured_at", payment.CapturedAt);
    }

    private static Payment BuildPayment(NpgsqlDataReader reader)
    {
        return Payment.Restore(
            PostgresReader.GetGuid(reader, "id"),
            PostgresReader.GetGuid(reader, "trip_id"),
            PostgresReader.GetGuid(reader, "user_id"),
            PostgresReader.GetDecimal(reader, "amount"),
            PostgresReader.GetEnum<PaymentStatus>(reader, "status"),
            PostgresReader.GetString(reader, "payment_method"),
            PostgresReader.GetNullableString(reader, "provider_reference"),
            PostgresReader.GetDateTimeOffset(reader, "created_at"),
            PostgresReader.GetNullableDateTimeOffset(reader, "captured_at"));
    }
}
