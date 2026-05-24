using EquipmentRental.database;
using EquipmentRental.dto.request;
using EquipmentRental.interfaces;
using EquipmentRental.model;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.services;

public class EquipmentService(RentalDbContext db) : IEquipmentService
{
    public async Task<IReadOnlyList<Equipment>> GetAllAsync()
    {
        return await db.Equipment
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<Equipment?> GetByIdAsync(Guid id)
    {
        return await db.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Equipment> CreateAsync(CreateEquipmentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Название оборудования не может быть пустым");
        }

        if (request.TotalUnits < 0)
        {
            throw new ArgumentException("Количество единиц не может быть отрицательным");
        }

        if (request.AvailableCount < 0 || request.AvailableCount > request.TotalUnits)
        {
            throw new ArgumentException("Доступное количество должно быть от 0 до общего количества");
        }

        if (request.DailyRate < 0)
        {
            throw new ArgumentException("Цена аренды не может быть отрицательной");
        }

        var equipment = new Equipment
        {
            Id = request.Id ?? Guid.NewGuid(),
            Name = request.Name,
            Category = request.Category,
            SerialNumber = request.SerialNumber,
            TotalUnits = request.TotalUnits,
            AvailableCount = request.AvailableCount,
            DailyRate = request.DailyRate
        };

        db.Equipment.Add(equipment);
        await db.SaveChangesAsync();

        return equipment;
    }

    public async Task<Equipment?> UpdateAsync(Guid id, UpdateEquipmentRequest request)
    {
        var equipment = await db.Equipment.FindAsync(id);
        if (equipment == null) return null;
        
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Название оборудования не может быть пустым");

        if (request.TotalUnits < 0)
            throw new ArgumentException("Количество единиц не может быть отрицательным");

        if (request.AvailableCount < 0 || request.AvailableCount > request.TotalUnits)
            throw new ArgumentException("Доступное количество должно быть от 0 до общего количества");

        if (request.DailyRate < 0)
            throw new ArgumentException("Цена аренды не может быть отрицательной");
        
        equipment.Name = request.Name;
        equipment.Category = request.Category;
        equipment.SerialNumber = request.SerialNumber;
        equipment.TotalUnits = request.TotalUnits;
        equipment.AvailableCount = request.AvailableCount;
        equipment.DailyRate = request.DailyRate;

        await db.SaveChangesAsync();

        return equipment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var equipment = await db.Equipment.FindAsync(id);
        if (equipment == null) return false;

        var activeRentals = await db.Rentals
            .Where(r => r.ReturnedAtUtc == null)
            .ToListAsync();

        var hasActiveRentals = activeRentals.Any(r => r.EquipmentQuantities.ContainsKey(id));

        if (hasActiveRentals)
        {
            throw new InvalidOperationException(
                "Нельзя удалить оборудование: оно используется в активных арендах");
        }

        db.Equipment.Remove(equipment);
        await db.SaveChangesAsync();

        return true;
    }
}