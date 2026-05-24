namespace EquipmentRental.dto.response;

public record CustomerActiveRentalsResponse
{
    public Guid CustomerId { get; init; }

    public string FullName { get; init; } = string.Empty;
    
    public int ActiveRentalsCount { get; init; }
    
    public bool CanRentMore { get; init; }
    
    public int MaxAllowed { get; init; }

    public string Reason { get; init; } = string.Empty;
};