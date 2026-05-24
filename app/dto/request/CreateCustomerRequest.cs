namespace EquipmentRental.dto.request;

public record CreateCustomerRequest
{
    public Guid? Id { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;
    
    public bool HasDepositPaid { get; init; }
    
    public decimal TotalFines { get; init; }
};