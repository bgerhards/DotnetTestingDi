namespace SampleDiProject.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWeatherForecast(this IServiceCollection services)
    {
        services.AddTransient<IWeatherForecastFactory, WeatherForecastFactory>();
        return services;
    }
}