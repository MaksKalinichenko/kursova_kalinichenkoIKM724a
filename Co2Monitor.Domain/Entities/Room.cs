namespace Co2Monitor.Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int VentilateThresholdPpm { get; set; } = 1000;
    public int DangerThresholdPpm { get; set; } = 2000;
    public List<Co2Measurement> Measurements { get; set; } = new();
}