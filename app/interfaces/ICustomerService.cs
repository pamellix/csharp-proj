using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.model;

namespace EquipmentRental.interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<CustomerActiveRentalsResponse?> GetActiveRentalsAsync(Guid id);
    Task<Customer> CreateAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<Customer?> PayFineAsync(Guid id, PayFineRequest request);
}