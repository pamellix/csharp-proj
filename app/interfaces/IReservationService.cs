using EquipmentRental.dto.request;
using EquipmentRental.model;

namespace EquipmentRental.interfaces;

public interface IReservationService
{
    Task<IReadOnlyList<Reservation>> GetAllAsync();
    Task<Reservation?> GetByIdAsync(Guid id);
    Task<Reservation> CreateAsync(CreateReservationRequest request);
    Task<Rental?> ActivateAsync(Guid reservationId);
    Task<bool> CancelAsync(Guid reservationId);
}