using EquipmentRental.api;
using EquipmentRental.database;
using EquipmentRental.dto;
using EquipmentRental.interfaces;
using EquipmentRental.services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Postgres");
builder.Services.AddDbContext<RentalDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
    await db.Database.EnsureCreatedAsync();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Equipment Rental API v1");
        options.RoutePrefix = "swagger";
    });
}

app.MapGet("/", () => Results.Ok(new
    {
        message = "Equipment Rental API работает",
        description = "Система проката фото/видео оборудования",
        endpoints = new[]
        {
            "/api/equipment - Управление оборудованием",
            "/api/customers - Управление клиентами",
            "/api/rentals - Аренда оборудования",
            "/api/reservations - Резервирование"
        }
    }))
    .WithTags("Root");

var api = app.MapGroup("/api");
api.MapEquipmentEndpoints();
api.MapCustomerEndpoints();
api.MapRentalsEndpoints();
api.MapReservationEndpoints();

await app.RunAsync();