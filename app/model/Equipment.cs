namespace EquipmentRental.model;

public class Equipment
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string? SerialNumber { get; set; } = string.Empty;
    
    public int TotalUnits { get; set; }
    
    public int AvailableCount { get; set; }
    
    public decimal DailyRate { get; set; }
}