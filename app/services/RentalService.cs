using EquipmentRental.database;
using EquipmentRental.dto.request;
using EquipmentRental.interfaces;
using EquipmentRental.model;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.services;

public class RentalService(RentalDbContext db) : IRentalService
{
    public async Task<IReadOnlyList<Rental>> GetAllAsync()
    {
        return await db.Rentals
            .AsNoTracking()
            .OrderByDescending(r => r.IssuedAtUtc)
            .ToListAsync();
    }

    public async Task<Rental?> GetByIdAsync(Guid id)
    {
        return await db.Rentals
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Rental> CreateAsync(CreateRentalRequest request)
    {
        if (request.EquipmentQuantities == null || request.EquipmentQuantities.Count == 0)
            throw new ArgumentException("Список оборудования не может быть пустым");

        if (request.EquipmentQuantities.Any(kv => kv.Value <= 0))
            throw new ArgumentException("Количество каждой единицы оборудования должно быть больше нуля");

        var customer = await db.Customers.FindAsync(request.CustomerId);
        if (customer == null)
            throw new ArgumentException("Клиент не найден");

        if (customer.TotalFines > 0)
        {
            throw new InvalidOperationException(
                $"Нельзя взять оборудование: есть неоплаченные штрафы {customer.TotalFines:F2}");
        }

        var activeRentalsCount = await db.Rentals
            .CountAsync(r => r.CustomerId == customer.Id && r.ReturnedAtUtc == null);

        int maxAllowed = customer.HasDepositPaid ? 3 : 1;
        int totalUnitsRequested = request.EquipmentQuantities.Values.Sum();

        if (activeRentalsCount + totalUnitsRequested > maxAllowed)
        {
            throw new InvalidOperationException($"Превышен лимит аренды. " +
                                                $"Разрешено: {maxAllowed} ед., активно: {activeRentalsCount}, " +
                                                $"запрошено: {totalUnitsRequested}");
        }

        var equipmentIds = request.EquipmentQuantities.Keys.ToList();
        var equipmentList = await db.Equipment
            .Where(e => equipmentIds.Contains(e.Id))
            .ToListAsync();

        if (equipmentList.Count != equipmentIds.Count)
        {
            var foundIds = equipmentList.Select(e => e.Id).ToHashSet();
            var missingIds = equipmentIds.Where(id => !foundIds.Contains(id));
            throw new ArgumentException(
                $"Оборудование не найдено: {string.Join(", ", missingIds)}");
        }

        foreach (var equipment in equipmentList)
        {
            int requestedQuantity = request.EquipmentQuantities[equipment.Id];
            if (equipment.AvailableCount < requestedQuantity)
            {
                throw new InvalidOperationException($"Недостаточно оборудования '{equipment.Name}': " +
                    $"доступно {equipment.AvailableCount}, запрошено {requestedQuantity}");
            }
            
            var activeReservation = await db.Reservations
                .FirstOrDefaultAsync(r =>
                    r.EquipmentId == equipment.Id &&
                    r.IsActive &&
                    r.ExpiresAtUtc > DateTime.UtcNow);

            if (activeReservation != null && request.CustomerId != activeReservation.CustomerId)
            {
                throw new InvalidOperationException(
                    $"Оборудование '{equipment.Name}' зарезервировано другим клиентом. " +
                    $"Резерв истекает: {activeReservation.ExpiresAtUtc:yyyy-MM-dd HH:mm}");
            }
        }

        foreach (var equipment in equipmentList)
        {
            int requestedQuantity = request.EquipmentQuantities[equipment.Id];
            equipment.AvailableCount -= requestedQuantity;
        }

        var rental = new Rental
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            EquipmentQuantities = request.EquipmentQuantities,
            IssuedAtUtc = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            ReturnedAtUtc = null,
            OverdueFine = 0
        };

        db.Rentals.Add(rental);
        await db.SaveChangesAsync();

        return rental;
    }

    public async Task<Rental?> ReturnAsync(Guid rentalId)
    {
        var rental = await db.Rentals.FindAsync(rentalId);
        if (rental == null) return null;

        if (rental.ReturnedAtUtc != null)
        {
            throw new InvalidOperationException(
                $"Оборудование уже возвращено {rental.ReturnedAtUtc:yyyy-MM-dd HH:mm}");
        }

        rental.ReturnedAtUtc = DateTime.UtcNow;

        if (rental.ReturnedAtUtc > rental.DueDate)
        {
            int overdueDays = (rental.ReturnedAtUtc.Value - rental.DueDate).Days;

            var equipmentIds = rental.EquipmentQuantities.Keys.ToList();
            var equipmentList = await db.Equipment
                .Where(e => equipmentIds.Contains(e.Id))
                .ToListAsync();

            decimal totalDailyRate = 0;
            foreach (var equipment in equipmentList)
            {
                int quantity = rental.EquipmentQuantities[equipment.Id];
                totalDailyRate += equipment.DailyRate * quantity;
            }

            rental.OverdueFine = overdueDays * totalDailyRate * 0.5m;

            var customer = await db.Customers.FindAsync(rental.CustomerId);
            if (customer != null)
            {
                customer.TotalFines += rental.OverdueFine;
            }
        }

        var equipmentIdsForReturn = rental.EquipmentQuantities.Keys.ToList();
        var equipmentToReturn = await db.Equipment.Where(e => equipmentIdsForReturn.Contains(e.Id)).ToListAsync();

        foreach (var equipment in equipmentToReturn)
        {
            int quantity = rental.EquipmentQuantities[equipment.Id];

            var activeReservation = await db.Reservations
                .FirstOrDefaultAsync(r => r.EquipmentId == equipment.Id
                                          && r.IsActive && r.ExpiresAtUtc > DateTime.UtcNow);

            equipment.AvailableCount += quantity;
        }
        await db.SaveChangesAsync();

        return rental;
    }
}