using System.Text.Json;
using EquipmentRental.model;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.database;

public class RentalDbContext(DbContextOptions<RentalDbContext> options) : DbContext(options)
{
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Rental> Rentals { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
            entity.Property(e => e.SerialNumber).HasMaxLength(50);
            entity.Property(e => e.DailyRate).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.FullName).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(300).IsRequired();
            entity.Property(c => c.TotalFines).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.Property(r => r.CustomerName).HasMaxLength(200).IsRequired();
            entity.Property(r => r.OverdueFine).HasPrecision(18, 2);

            entity.Property(r => r.EquipmentQuantities)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?) null),
                    v => JsonSerializer.Deserialize<Dictionary<Guid, int>>(v, (JsonSerializerOptions?) null ) ?? new()
                    );
        });

        modelBuilder.Entity<Reservation>();
    }
}