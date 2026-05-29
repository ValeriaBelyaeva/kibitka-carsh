using Kibitka.Crm.Application.Abstractions;
using Kibitka.Crm.Infrastructure.Repositories;
using Kibitka.Crm.Infrastructure.Redis;
using Kibitka.Crm.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Kibitka.Crm.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCrmInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(_ =>
        {
            string connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Postgres")
                ?? "Host=localhost;Port=5432;Database=kibitka;Username=kibitka;Password=kibitka";

            return NpgsqlDataSource.Create(connectionString);
        });

        services.AddSingleton<IUserAccountRepository, UserAccountRepository>();
        services.AddSingleton<IDriverProfileRepository, DriverProfileRepository>();
        services.AddSingleton<ICarRepository, CarRepository>();
        services.AddSingleton<IBookingRepository, BookingRepository>();
        services.AddSingleton<ITripRepository, TripRepository>();
        services.AddSingleton<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IPricingPolicyRepository, PricingPolicyRepository>();
        services.AddSingleton<IBookingHoldStore>(_ =>
        {
            string? redisConnectionString = Environment.GetEnvironmentVariable("Redis__ConnectionString");

            if (string.IsNullOrWhiteSpace(redisConnectionString))
                return new InMemoryBookingHoldStore();

            return new RedisBookingHoldStore(redisConnectionString);
        });

        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
