using EquipmentRental.dto.response;
using EquipmentRental.model;

namespace EquipmentRental.dto;

public class Mapper : IMapper
{
    public EquipmentResponse Map(Equipment equipment)
    {
        return new EquipmentResponse
        {
            Id = equipment.Id,
            Name = equipment.Name,
            Category = equipment.Category,
            SerialNumber = equipment.SerialNumber,
            TotalUnits = equipment.TotalUnits,
            AvailableCount = equipment.AvailableCount,
            DailyRate = equipment.DailyRate
        };
    }

    public CustomerResponse Map(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            HasDepositPaid = customer.HasDepositPaid,
            TotalFines = customer.TotalFines
        };
    }
    
     public RentalResponse Map(Rental rental)
    {
        return new RentalResponse
        {
            Id = rental.Id,
            CustomerId = rental.CustomerId,
            CustomerName = rental.CustomerName,
            EquipmentQuantities = rental.EquipmentQuantities,
            IssuedAtUtc = rental.IssuedAtUtc,
            DueDate = rental.DueDate,
            ReturnedAtUtc = rental.ReturnedAtUtc,
            OverdueFine = rental.OverdueFine
        };
    }

    public ReservationResponse Map(Reservation reservation)
    {
        var timeRemaining = reservation.IsActive && reservation.ExpiresAtUtc > DateTime.UtcNow
            ? $"{{(reservation.ExpiresAtUtc - DateTime.UtcNow).TotalHours:F1}} часов"
            : "Истёк";
        
        return new ReservationResponse
        {
            Id = reservation.Id,
            EquipmentId = reservation.EquipmentId,
            CustomerId = reservation.CustomerId,
            ReservedAtUtc = reservation.ReservedAtUtc,
            ExpiresAtUtc = reservation.ExpiresAtUtc,
            IsActive = reservation.IsActive,
            TimeRemaining = timeRemaining
        };
    }
}