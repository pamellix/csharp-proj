using EquipmentRental.database;
using EquipmentRental.dto.request;
using EquipmentRental.interfaces;
using EquipmentRental.model;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.services;

public class ReservationService(RentalDbContext db) : IReservationService
{
    public async Task<IReadOnlyList<Reservation>> GetAllAsync()
    {
        return await db.Reservations
            .AsNoTracking()
            .OrderByDescending(r => r.ReservedAtUtc)
            .ToListAsync();
    }

    public async Task<Reservation?> GetByIdAsync(Guid id)
    {
        return await db.Reservations
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reservation> CreateAsync(CreateReservationRequest request)
    {
        var equipment = await db.Equipment.FindAsync(request.EquipmentId);
        if (equipment == null) 
            throw new ArgumentException("Оборудование не найдено");

        var customer = await db.Customers.FindAsync(request.CustomerId);
        if (customer == null)
            throw new ArgumentException("Клиент не найден");

        if (customer.TotalFines > 0)
        {
            throw new InvalidOperationException(
                $"Нельзя создать резерв: есть неоплаченные штрафы {customer.TotalFines:F2} рублей");
        }

        if (equipment.AvailableCount > 0)
        {
            throw new InvalidOperationException(
                $"Резерв не требуется: доступно {equipment.AvailableCount} ед. оборудования '{equipment.Name}'");
        }

        var existingReservation = await db.Reservations
            .FirstOrDefaultAsync(r =>
                r.EquipmentId == request.EquipmentId &&
                r.CustomerId == request.CustomerId &&
                r.IsActive &&
                r.ExpiresAtUtc > DateTime.UtcNow);

        if (existingReservation != null)
        {
            throw new InvalidOperationException(
                "У вас уже есть активный резерв на это оборудование");
        }

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            EquipmentId = request.EquipmentId,
            CustomerId = request.CustomerId,
            ReservedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(48),
            IsActive = true
        };

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        return reservation;
    }

    public async Task<Rental?> ActivateAsync(Guid reservationId)
    {
        var reservation = await db.Reservations.FindAsync(reservationId);
        if (reservation == null) return null;
        
        if (!reservation.IsActive)
        {
            throw new InvalidOperationException("Резерв уже использован или отменён");
        }

        if (reservation.ExpiresAtUtc <= DateTime.UtcNow)
        {
            reservation.IsActive = false;
            await db.SaveChangesAsync();
            throw new InvalidOperationException("Резерв истёк");
        }

        var equipment = await db.Equipment.FindAsync(reservation.EquipmentId);
        var customer = await db.Customers.FindAsync(reservation.CustomerId);
        
        if (equipment == null || customer == null)
        {
            throw new InvalidOperationException("Оборудование или клиент не найдены");
        }

        if (equipment.AvailableCount < 1)
        {
            throw new InvalidOperationException(
                "Оборудование ещё не вернули. Резерв остаётся активным");
        }

        var activeRentalCount = await db.Rentals
            .CountAsync(r => r.CustomerId == customer.Id && r.ReturnedAtUtc == null);

        int maxAllowed = customer.HasDepositPaid ? 3 : 1;
        
        if (activeRentalCount >= maxAllowed)
        {
            throw new InvalidOperationException(
                $"Превышен лимит аренды ({maxAllowed} ед.). Верните оборудование перед активацией резерва");
        }

        var rental = new Rental
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            EquipmentQuantities = new Dictionary<Guid, int>
            {
                { equipment.Id, 1 }
            },
            IssuedAtUtc = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            ReturnedAtUtc = null,
            OverdueFine = 0
        };

        equipment.AvailableCount -= 1;

        reservation.IsActive = false;

        db.Rentals.Add(rental);

        await db.SaveChangesAsync();

        return rental;
    }

    public async Task<bool> CancelAsync(Guid reservationId)
    {
        var reservation = await db.Reservations.FindAsync(reservationId);
        if (reservation == null) return false;

        if (!reservation.IsActive)
        {
            throw new InvalidOperationException("Резерв уже неактивен");
        }

        reservation.IsActive = false;
        await db.SaveChangesAsync();

        return true;
    }
}