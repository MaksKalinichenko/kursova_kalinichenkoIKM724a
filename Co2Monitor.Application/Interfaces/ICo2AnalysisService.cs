using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Interfaces;

public interface ICo2AnalysisService
{
    AnalysisResultDto Analyze(int ppm, int ventilateThresholdPpm = 1000, int dangerThresholdPpm = 2000);
}