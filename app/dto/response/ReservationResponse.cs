namespace EquipmentRental.dto.response;

public record ReservationResponse
{
    public Guid Id { get; init; }
    
    public Guid EquipmentId { get; init; }
    
    public Guid CustomerId { get; init; }
    
    public DateTime ReservedAtUtc { get; init; }
    
    public DateTime ExpiresAtUtc { get; init; }
    
    public bool IsActive { get; init; }

    public string TimeRemaining { get; init; } = string.Empty;
};