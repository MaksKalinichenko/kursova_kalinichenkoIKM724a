using Co2Monitor.Domain.Enums;

namespace Co2Monitor.Domain.Entities;

public class Co2Measurement
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room? Room { get; set; }
    public int Ppm { get; set; }
    public Co2Level Level { get; set; }
    public string Recommendation { get; set; } = string.Empty;
    public DateTime MeasuredAt { get; set; }
}