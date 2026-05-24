namespace EquipmentRental.model;

public class Rental
{
    public Guid Id { get; set; }
    
    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public Dictionary<Guid, int> EquipmentQuantities { get; set; } = new();
    
    public DateTime IssuedAtUtc { get; set; }
    
    public DateTime DueDate { get; set; }
    
    public DateTime? ReturnedAtUtc { get; set; }
    
    public decimal OverdueFine { get; set; }
}