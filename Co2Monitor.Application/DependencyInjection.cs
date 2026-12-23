using Co2Monitor.Application.Interfaces;
using Co2Monitor.Application.Mapping;
using Co2Monitor.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Co2Monitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ICo2AnalysisService, Co2AnalysisService>();
        services.AddScoped<IMeasurementService, MeasurementService>();
        services.AddScoped<IRoomService, RoomService>();
        return services;
    }
}