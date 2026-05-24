using EquipmentRental.database;
using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.interfaces;
using EquipmentRental.model;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.services;

public class CustomerService(RentalDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await db.Customers
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CustomerActiveRentalsResponse?> GetActiveRentalsAsync(Guid id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null) return null;

        var activeRentalsCount = await db.Rentals
            .CountAsync(r => r.CustomerId == id && r.ReturnedAtUtc == null);

        int maxAllowed = customer.HasDepositPaid ? 3 : 1;
        bool canRentMore = activeRentalsCount < maxAllowed && customer.TotalFines == 0;

        string reason = "";
        if (customer.TotalFines > 0) 
            reason = $"Есть неоплаченные штрафы: {customer.TotalFines:F2}₽";
        else if (activeRentalsCount >= maxAllowed)
            reason = "Достигнут лимит активных аренд";

        return new CustomerActiveRentalsResponse
        {
            CustomerId = customer.Id,
            FullName = customer.FullName,
            ActiveRentalsCount = activeRentalsCount,
            CanRentMore = canRentMore,
            MaxAllowed = maxAllowed,
            Reason = reason
        };
    }

    public async Task<Customer> CreateAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("Имя клиента не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email не может быть пустым");

        if (request.TotalFines < 0)
            throw new ArgumentException("Штрафы не могут быть отрицательными");

        var customer = new Customer
        {
            Id = request.Id ?? Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            HasDepositPaid = request.HasDepositPaid,
            TotalFines = request.TotalFines
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        return customer;
    }

    public async Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null) return null;
        
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("Имя клиента не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email не может быть пустым");

        customer.FullName = request.FullName;
        customer.Email = request.Email;
        customer.HasDepositPaid = request.HasDepositPaid;

        await db.SaveChangesAsync();

        return customer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null) return false;

        var hasActiveRentals = await db.Rentals
            .AnyAsync(r => r.CustomerId == id && r.ReturnedAtUtc == null);

        if (hasActiveRentals)
        {
            throw new InvalidOperationException(
                "Нельзя удалить клиента: у него есть активные аренды");
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<Customer?> PayFineAsync(Guid id, PayFineRequest request)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null)
            return null;

        if (request.Amount <= 0)
            throw new ArgumentException("Сумма оплаты должна быть больше нуля");
        
        if (request.Amount > customer.TotalFines)
            throw new ArgumentException(
                $"Сумма оплаты ({request.Amount:F2}₽) превышает сумму штрафов ({customer.TotalFines:F2}₽)");

        customer.TotalFines -= request.Amount;
        await db.SaveChangesAsync();

        return customer;
    }
}