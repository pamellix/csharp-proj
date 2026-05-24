namespace EquipmentRental.model;

public class Customer
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    
    public bool HasDepositPaid { get; set; }
    
    public decimal TotalFines { get; set; }
}