namespace EquipmentRental.dto.request;

public record CreateReservationRequest
{
    public Guid CustomerId { get; init; }
    
    public Guid EquipmentId { get; init; }
};