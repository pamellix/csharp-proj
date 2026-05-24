using EquipmentRental.dto.request;
using EquipmentRental.model;

namespace EquipmentRental.interfaces;

public interface IRentalService
{
    Task<IReadOnlyList<Rental>> GetAllAsync();
    Task<Rental?> GetByIdAsync(Guid id);
    Task<Rental> CreateAsync(CreateRentalRequest request);
    Task<Rental?> ReturnAsync(Guid rentalId);
}