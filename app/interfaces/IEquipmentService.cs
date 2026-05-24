using EquipmentRental.dto.request;
using EquipmentRental.model;

namespace EquipmentRental.interfaces;

public interface IEquipmentService
{
    Task<IReadOnlyList<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(Guid id);
    Task<Equipment> CreateAsync(CreateEquipmentRequest request);
    Task<Equipment?> UpdateAsync(Guid id, UpdateEquipmentRequest request);
    Task<bool> DeleteAsync(Guid id);
}