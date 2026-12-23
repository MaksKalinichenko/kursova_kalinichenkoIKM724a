using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Services;

public class Co2AnalysisService : ICo2AnalysisService
{
    public const int MinPpm = 0;
    public const int MaxPpm = 10000;

    public AnalysisResultDto Analyze(int ppm, int ventilateThresholdPpm = 1000, int dangerThresholdPpm = 2000)
    {
        if (ppm < MinPpm || ppm > MaxPpm)
            throw new ArgumentOutOfRangeException(nameof(ppm), ppm, $"CO2 має бути в межах {MinPpm}–{MaxPpm} ppm.");
        if (ventilateThresholdPpm <= 0 || ventilateThresholdPpm >= dangerThresholdPpm)
            throw new ArgumentException("Поріг «провітрити» має бути додатним і меншим за поріг «небезпечно».");

        var level = ppm >= dangerThresholdPpm ? Co2Level.Dangerous
                  : ppm > ventilateThresholdPpm ? Co2Level.Ventilate
                  : Co2Level.Normal;

        return new AnalysisResultDto { Ppm = ppm, Level = level, Recommendation = GetRecommendation(level) };
    }

    public static string GetRecommendation(Co2Level level) => level switch
    {
        Co2Level.Normal => "Нормально. Рівень CO₂ у нормі, додаткових дій не потрібно.",
        Co2Level.Ventilate => "Провітріть приміщення. Рівень CO₂ підвищений.",
        Co2Level.Dangerous => "Небезпечно! Залиште приміщення та інтенсивно провітріть його.",
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
}