namespace EquipmentRental.dto.request;

public record CreateEquipmentRequest
{
    public Guid? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; init; } = string.Empty;
    
    public string? SerialNumber { get; init; }
    
    public int TotalUnits { get; init; }
    
    public int AvailableCount { get; init; }
    
    public decimal DailyRate { get; init; }
}