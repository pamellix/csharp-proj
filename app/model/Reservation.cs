namespace EquipmentRental.model;

public class Reservation
{
    public Guid Id { get; set; }
    
    public Guid EquipmentId { get; set; }
    
    public Guid CustomerId { get; set; }
    
    public DateTime ReservedAtUtc { get; set; }
    
    public DateTime ExpiresAtUtc { get; set; }
    
    public bool IsActive { get; set; }
}