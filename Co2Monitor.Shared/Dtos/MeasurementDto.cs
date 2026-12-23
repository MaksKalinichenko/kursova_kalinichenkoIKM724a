using Co2Monitor.Domain.Enums;

namespace Co2Monitor.Shared.Dtos;

public class MeasurementDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int Ppm { get; set; }
    public Co2Level Level { get; set; }
    public string Recommendation { get; set; } = string.Empty;
    public DateTime MeasuredAt { get; set; }
}