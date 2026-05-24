namespace EquipmentRental.dto.request;

public record CreateRentalRequest
{
    public Guid CustomerId { get; init; }

    public Dictionary<Guid, int> EquipmentQuantities { get; init; } = new();
};