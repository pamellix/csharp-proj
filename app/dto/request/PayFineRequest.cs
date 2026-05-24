namespace EquipmentRental.dto.request;

public record PayFineRequest
{
    public decimal Amount { get; init; }
};