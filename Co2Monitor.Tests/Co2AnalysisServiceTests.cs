using Co2Monitor.Application.Services;
using Co2Monitor.Domain.Enums;
using Xunit;

namespace Co2Monitor.Tests;

public class Co2AnalysisServiceTests
{
    private readonly Co2AnalysisService _sut = new();

    [Theory]
    [InlineData(400, Co2Level.Normal)]
    [InlineData(800, Co2Level.Normal)]
    [InlineData(1500, Co2Level.Ventilate)]
    [InlineData(3500, Co2Level.Dangerous)]
    public void Analyze_TypicalValues_ReturnsExpectedLevel(int ppm, Co2Level expected) =>
        Assert.Equal(expected, _sut.Analyze(ppm).Level);

    [Theory]
    [InlineData(0, Co2Level.Normal)]
    [InlineData(1000, Co2Level.Normal)]
    [InlineData(1001, Co2Level.Ventilate)]
    [InlineData(1999, Co2Level.Ventilate)]
    [InlineData(2000, Co2Level.Dangerous)]
    [InlineData(10000, Co2Level.Dangerous)]
    public void Analyze_BoundaryValues_ReturnsExpectedLevel(int ppm, Co2Level expected) =>
        Assert.Equal(expected, _sut.Analyze(ppm).Level);

    [Fact]
    public void Analyze_CustomThresholds_AreRespected()
    {
        Assert.Equal(Co2Level.Ventilate, _sut.Analyze(900, 800, 1500).Level);
        Assert.Equal(Co2Level.Dangerous, _sut.Analyze(1500, 800, 1500).Level);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10001)]
    public void Analyze_PpmOutOfRange_Throws(int ppm) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Analyze(ppm));

    [Theory]
    [InlineData(2000, 1000)]
    [InlineData(1000, 1000)]
    [InlineData(0, 1000)]
    public void Analyze_InvalidThresholds_Throws(int vent, int danger) =>
        Assert.Throws<ArgumentException>(() => _sut.Analyze(500, vent, danger));

    [Theory]
    [InlineData(Co2Level.Normal, "Нормально")]
    [InlineData(Co2Level.Ventilate, "Провітріть")]
    [InlineData(Co2Level.Dangerous, "Небезпечно")]
    public void Recommendation_MatchesLevel(Co2Level level, string expectedStart) =>
        Assert.StartsWith(expectedStart, Co2AnalysisService.GetRecommendation(level));

    [Fact]
    public void GetRecommendation_UnknownLevel_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Co2AnalysisService.GetRecommendation((Co2Level)99));
}