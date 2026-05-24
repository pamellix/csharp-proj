namespace EquipmentRental.dto.response;

public record RentalResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public Dictionary<Guid, int> EquipmentQuantities { get; init; } = new();
    public DateTime IssuedAtUtc { get; init; }
    public DateTime DueDate { get; init; }
    public DateTime? ReturnedAtUtc { get; init; }
    public decimal OverdueFine { get; init; }
};