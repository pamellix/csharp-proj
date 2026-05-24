namespace EquipmentRental.dto.request;

public record UpdateCustomerRequest
{
    public string FullName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;
    
    public bool HasDepositPaid { get; init; }
}