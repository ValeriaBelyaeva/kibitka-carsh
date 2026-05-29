using Kibitka.Crm.Api.Middleware;
using Kibitka.Crm.Application.Services;
using Kibitka.Crm.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddCrmInfrastructure();

builder.Services.AddSingleton<AuthApplicationService>();
builder.Services.AddSingleton<CarsApplicationService>();
builder.Services.AddSingleton<RentalApplicationService>();
builder.Services.AddSingleton<BookingApplicationService>();
builder.Services.AddSingleton<WalletApplicationService>();
builder.Services.AddSingleton<CrmApplicationService>();
builder.Services.AddSingleton<DriverProfilesApplicationService>();
builder.Services.AddSingleton<PaymentsApplicationService>();

var app = builder.Build();

app.UseMiddleware<ApiExceptionHandlingMiddleware>();
app.UseCors("frontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapGet("/", () => Results.Ok(new
{
    service = "Kibitka CRM API",
    description = "Demo CRM and public API for Kibitka carsharing Telegram WebApp",
    infrastructure = new
    {
        postgres = "SQL schema and demo scripts are mounted from /database",
        redis = "Booking TTL holds use Redis__ConnectionString when configured",
    },
    scenario = "Driver profile check -> booking with TTL -> trip start -> route checkpoints -> finish -> payment",
    demoCredentials = new
    {
        phone = "+79990000000",
        pin = "0000",
        fallbackPinForSeededUsers = "1234",
    },
}));

app.Run();
