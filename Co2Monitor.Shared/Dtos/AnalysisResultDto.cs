using Co2Monitor.Domain.Enums;

namespace Co2Monitor.Shared.Dtos;

public class AnalysisResultDto
{
    public int Ppm { get; set; }
    public Co2Level Level { get; set; }
    public string Recommendation { get; set; } = string.Empty;
}