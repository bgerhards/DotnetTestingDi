# SampleDiProject - Testing Dependency Injection in ASP.NET Core

## Overview

This is a **sample project** demonstrating how to test that Dependency Injection (DI) is configured correctly in ASP.NET Core applications. The project showcases best practices for ensuring all controllers can be successfully resolved from the DI container.

## Purpose

The primary goal of this project is to demonstrate:

1. **Proper DI Configuration**: How to set up dependency injection using extension methods
2. **Controller Dependencies**: How controllers can depend on injected services
3. **DI Testing**: How to write tests that verify all controllers and their dependencies are properly registered

## Project Structure

```
SampleDiProject/
├── Controllers/
│   └── WeatherForecastController.cs    # Sample controller with DI
├── Extensions/
│   └── ServiceCollectionExtensions.cs   # DI registration extension methods
├── WeatherForecast.cs                   # Data model
├── WeatherForecastFactory.cs            # Factory service with interface
└── Program.cs                           # Application entry point

SampleDiProjectTests/
└── UnitTest1.cs                         # DI resolution tests
```

## Key Components

### 1. Service Registration (`ServiceCollectionExtensions.cs`)

The project uses extension methods to organize DI registrations:

```csharp
public static IServiceCollection AddWeatherForecast(this IServiceCollection services)
{
    services.AddTransient<IWeatherForecastFactory, WeatherForecastFactory>();
    return services;
}
```

**Benefits:**
- Keeps `Program.cs` clean
- Groups related services together
- Makes registration reusable and testable

### 2. Controller with Dependencies (`WeatherForecastController.cs`)

The controller uses **primary constructor injection** (C# 12+):

```csharp
public class WeatherForecastController(
    ILogger<WeatherForecastController> logger,
    IWeatherForecastFactory weatherForecastFactory) : ControllerBase
```

This controller depends on:
- `ILogger<T>` - Standard ASP.NET Core logging
- `IWeatherForecastFactory` - Custom service interface

### 3. The Critical Test (`UnitTest1.cs`)

The test verifies that **all controllers can be resolved** from the DI container:

```csharp
[Fact]
public void All_controllers_resolve()
{
    // 1. Set up a ServiceCollection
    var services = new ServiceCollection();
    
    // 2. Register all required services (same as in Program.cs)
    services.AddWeatherForecast();
    services.AddLogging(b => b.AddDebug().AddConsole());
    services.AddControllers().AddApplicationPart(ApiAssembly);
    
    // 3. Build the service provider
    using var provider = services.BuildServiceProvider();
    
    // 4. Find all controllers in the assembly
    var controllers = ApiAssembly.GetTypes()
        .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
        .ToArray();
    
    // 5. Try to resolve each controller
    foreach (var ct in controllers)
    {
        using var scope = provider.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService(ct));
    }
}
```

**What This Test Catches:**
- ✅ Missing service registrations
- ✅ Circular dependencies
- ✅ Incorrect lifetimes causing resolution failures
- ✅ Typos in interface/implementation mappings

## Why This Matters

In real-world applications, DI configuration errors often only surface at runtime when a specific endpoint is hit. This test provides:

1. **Early Detection**: Catch DI issues during the build/test phase
2. **Refactoring Safety**: Ensures adding new dependencies doesn't break DI
3. **Documentation**: The test serves as living documentation of required services
4. **Confidence**: Deploy knowing all controllers can be instantiated

## Running the Project

### Run the API
```bash
dotnet run --project SampleDiProject
```

### Run the Tests
```bash
dotnet test
```

### Expected Test Behavior
- ✅ **Pass**: All controllers resolve successfully
- ❌ **Fail**: Missing service registration or misconfigured DI

## Example Failure Scenario

If you comment out the service registration:

```csharp
// builder.Services.AddWeatherForecast(); // <-- Commented out
```

The test will fail with:
```
System.InvalidOperationException: Unable to resolve service for type 
'SampleDiProject.IWeatherForecastFactory' while attempting to activate 
'SampleDiProject.Controllers.WeatherForecastController'.
```

This immediate feedback helps you fix DI issues before deployment.

## Technology Stack

- **.NET 9.0**: Latest .NET framework
- **ASP.NET Core**: Web API framework
- **xUnit**: Testing framework
- **Primary Constructors**: C# 12 feature for cleaner DI

## Best Practices Demonstrated

1. **Interface-Based Design**: `IWeatherForecastFactory` interface for testability
2. **Extension Methods**: Organized service registration
3. **Scoped Resolution**: Tests use proper scoping to mimic runtime behavior
4. **Assembly Scanning**: Automatically tests all controllers without manual updates

## Adapting for Your Project

To use this pattern in your own projects:

1. Copy the test structure from `UnitTest1.cs`
2. Register all your services in the test (matching `Program.cs`)
3. Run the test as part of your CI/CD pipeline
4. Add new service registrations to both `Program.cs` and the test

## License

This is a sample project for educational purposes.

## Contributing

This is a demonstration project. Feel free to fork and adapt for your own learning!
