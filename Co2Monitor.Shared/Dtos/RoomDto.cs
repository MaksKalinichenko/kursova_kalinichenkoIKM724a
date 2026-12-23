namespace Co2Monitor.Shared.Dtos;

public class RoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int VentilateThresholdPpm { get; set; }
    public int DangerThresholdPpm { get; set; }
}