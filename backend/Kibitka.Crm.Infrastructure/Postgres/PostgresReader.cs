using Npgsql;
using NpgsqlTypes;

namespace Kibitka.Crm.Infrastructure.Postgres;

internal static class PostgresReader
{
    public static Guid GetGuid(NpgsqlDataReader reader, string name)
    {
        return reader.GetGuid(reader.GetOrdinal(name));
    }

    public static Guid? GetNullableGuid(NpgsqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetGuid(ordinal);
    }

    public static string GetString(NpgsqlDataReader reader, string name)
    {
        return reader.GetString(reader.GetOrdinal(name));
    }

    public static string? GetNullableString(NpgsqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static int GetInt32(NpgsqlDataReader reader, string name)
    {
        return reader.GetInt32(reader.GetOrdinal(name));
    }

    public static decimal GetDecimal(NpgsqlDataReader reader, string name)
    {
        return reader.GetDecimal(reader.GetOrdinal(name));
    }

    public static double GetDouble(NpgsqlDataReader reader, string name)
    {
        return reader.GetDouble(reader.GetOrdinal(name));
    }

    public static bool GetBoolean(NpgsqlDataReader reader, string name)
    {
        return reader.GetBoolean(reader.GetOrdinal(name));
    }

    public static DateOnly GetDateOnly(NpgsqlDataReader reader, string name)
    {
        return reader.GetFieldValue<DateOnly>(reader.GetOrdinal(name));
    }

    public static DateTimeOffset GetDateTimeOffset(NpgsqlDataReader reader, string name)
    {
        DateTime dateTime = reader.GetDateTime(reader.GetOrdinal(name));
        return EnsureUtc(dateTime);
    }

    public static DateTimeOffset? GetNullableDateTimeOffset(NpgsqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);

        if (reader.IsDBNull(ordinal))
            return null;

        DateTime dateTime = reader.GetDateTime(ordinal);
        return EnsureUtc(dateTime);
    }

    public static TEnum GetEnum<TEnum>(NpgsqlDataReader reader, string name)
        where TEnum : struct
    {
        return Enum.Parse<TEnum>(reader.GetString(reader.GetOrdinal(name)), ignoreCase: true);
    }

    public static void AddNullableUuid(NpgsqlCommand command, string name, Guid? value)
    {
        NpgsqlParameter parameter = command.Parameters.Add(name, NpgsqlDbType.Uuid);
        parameter.Value = value is null ? DBNull.Value : value.Value;
    }

    public static void AddNullableText(NpgsqlCommand command, string name, string? value)
    {
        NpgsqlParameter parameter = command.Parameters.Add(name, NpgsqlDbType.Text);
        parameter.Value = value is null ? DBNull.Value : value;
    }

    public static void AddNullableDouble(NpgsqlCommand command, string name, double? value)
    {
        NpgsqlParameter parameter = command.Parameters.Add(name, NpgsqlDbType.Double);
        parameter.Value = value is null ? DBNull.Value : value.Value;
    }

    public static void AddNullableTimestampTz(NpgsqlCommand command, string name, DateTimeOffset? value)
    {
        NpgsqlParameter parameter = command.Parameters.Add(name, NpgsqlDbType.TimestampTz);
        parameter.Value = value is null ? DBNull.Value : value.Value.UtcDateTime;
    }

    public static void AddNullableTimestampTz(NpgsqlCommand command, string name, DateTime? value)
    {
        NpgsqlParameter parameter = command.Parameters.Add(name, NpgsqlDbType.TimestampTz);
        parameter.Value = value is null ? DBNull.Value : value.Value;
    }

    public static DateTime ToUtcDateTime(DateTimeOffset value)
    {
        return value.UtcDateTime;
    }

    private static DateTimeOffset EnsureUtc(DateTime value)
    {
        DateTime utcValue = value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        };

        return new DateTimeOffset(utcValue);
    }
}
