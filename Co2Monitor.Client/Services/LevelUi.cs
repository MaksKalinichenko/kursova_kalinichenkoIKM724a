using Co2Monitor.Domain.Enums;

namespace Co2Monitor.Client.Services;

public static class LevelUi
{
    public static string Css(Co2Level l) => $"lvl-{(int)l}";

    public static string Label(Co2Level l) => l switch
    {
        Co2Level.Normal => "Нормально",
        Co2Level.Ventilate => "Провітрити",
        Co2Level.Dangerous => "Небезпечно",
        _ => l.ToString()
    };
}