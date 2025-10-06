using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SampleDiProject.Extensions;
using SampleDiProject.Controllers;

namespace SampleDiProjectTests;

public class UnitTest1
{
    private static readonly Assembly ApiAssembly = typeof(WeatherForecastController).Assembly;

    [Fact]
    public void All_controllers_resolve()
    {
        var services = new ServiceCollection();

        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        services.AddSingleton<IConfiguration>(config);

        services.AddWeatherForecast();
        services.AddLogging(b => b.AddDebug().AddConsole());

        services.AddControllers()
            .AddApplicationPart(ApiAssembly)
            .AddControllersAsServices();

        using var provider = services.BuildServiceProvider();
        var controllers = ApiAssembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
            .ToArray();

        Assert.NotEmpty(controllers);
        foreach (var ct in controllers)
        {
            using var scope = provider.CreateScope();
            Assert.NotNull(scope.ServiceProvider.GetRequiredService(ct));
        }
    }
}