using Microsoft.AspNetCore.Mvc;

namespace SampleDiProject.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController(
    ILogger<WeatherForecastController> logger,
    IWeatherForecastFactory weatherForecastFactory) : ControllerBase
{
    public ILogger<WeatherForecastController> Logger { get; } = logger;

    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5)
            .Select(weatherForecastFactory.Create)
            .ToArray();
    }
}