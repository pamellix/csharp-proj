namespace EquipmentRental.dto.request;

public record UpdateEquipmentRequest
{
    public string Name { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;
    
    public string? SerialNumber { get; init; }
    
    public int TotalUnits { get; init; }
    
    public int AvailableCount { get; init; }
    
    public decimal DailyRate { get; init; }
}