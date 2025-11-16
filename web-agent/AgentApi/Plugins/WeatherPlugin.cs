using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Plugin that provides weather information.
/// This is a mock implementation - replace with real weather API for production.
/// </summary>
public class WeatherPlugin
{
    // Mock weather data for demonstration
    private static readonly Dictionary<string, WeatherData> MockWeatherData = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Seattle"] = new("Seattle", 45, "Cloudy with light rain", 85, 8),
        ["New York"] = new("New York", 38, "Clear skies", 55, 12),
        ["Los Angeles"] = new("Los Angeles", 68, "Sunny", 40, 5),
        ["Chicago"] = new("Chicago", 32, "Snow showers", 70, 15),
        ["Miami"] = new("Miami", 78, "Partly cloudy", 75, 10),
        ["San Francisco"] = new("San Francisco", 55, "Foggy", 80, 6),
        ["Denver"] = new("Denver", 42, "Sunny", 30, 8),
        ["Boston"] = new("Boston", 35, "Overcast", 60, 14),
        ["Austin"] = new("Austin", 65, "Clear", 50, 7),
        ["Portland"] = new("Portland", 48, "Rainy", 90, 6),
        ["London"] = new("London", 45, "Overcast with drizzle", 85, 10),
        ["Tokyo"] = new("Tokyo", 52, "Partly cloudy", 60, 8),
        ["Paris"] = new("Paris", 48, "Cloudy", 70, 12),
        ["Sydney"] = new("Sydney", 75, "Sunny and warm", 55, 15),
    };

    [KernelFunction, Description("Gets the current weather for a specified city")]
    public string GetWeather(
        [Description("The name of the city to get weather for")] string city)
    {
        if (MockWeatherData.TryGetValue(city.Trim(), out var weather))
        {
            return $"""
                Weather in {weather.City}:
                🌡️ Temperature: {weather.TemperatureF}°F ({ToCelsius(weather.TemperatureF):F1}°C)
                ☁️ Conditions: {weather.Conditions}
                💧 Humidity: {weather.Humidity}%
                💨 Wind: {weather.WindMph} mph
                """;
        }

        // Return generic weather for unknown cities
        var random = new Random(city.GetHashCode());
        var temp = random.Next(30, 80);
        var conditions = new[] { "Partly cloudy", "Sunny", "Overcast", "Clear" }[random.Next(4)];
        
        return $"""
            Weather in {city}:
            🌡️ Temperature: {temp}°F ({ToCelsius(temp):F1}°C)
            ☁️ Conditions: {conditions}
            💧 Humidity: {random.Next(40, 90)}%
            💨 Wind: {random.Next(5, 20)} mph
            (Note: This is simulated data)
            """;
    }

    [KernelFunction, Description("Gets a weather forecast for the next few days")]
    public string GetForecast(
        [Description("The name of the city to get forecast for")] string city,
        [Description("Number of days to forecast (1-5)")] int days = 3)
    {
        days = Math.Clamp(days, 1, 5);
        var random = new Random(city.GetHashCode());
        var forecast = new List<string> { $"📅 {days}-day forecast for {city}:\n" };
        
        for (int i = 1; i <= days; i++)
        {
            var date = DateTime.Today.AddDays(i);
            var high = random.Next(40, 85);
            var low = high - random.Next(10, 20);
            var conditions = new[] { "Sunny", "Partly cloudy", "Cloudy", "Rain showers", "Clear" }[random.Next(5)];
            
            forecast.Add($"  {date:ddd, MMM dd}: High {high}°F, Low {low}°F - {conditions}");
        }

        forecast.Add("\n(Note: This is simulated forecast data)");
        return string.Join("\n", forecast);
    }

    [KernelFunction, Description("Compares weather between two cities")]
    public string CompareWeather(
        [Description("First city to compare")] string city1,
        [Description("Second city to compare")] string city2)
    {
        var weather1 = GetWeatherData(city1);
        var weather2 = GetWeatherData(city2);

        var tempDiff = Math.Abs(weather1.TemperatureF - weather2.TemperatureF);
        var warmer = weather1.TemperatureF > weather2.TemperatureF ? city1 : city2;

        return $"""
            Weather Comparison:
            
            📍 {city1}: {weather1.TemperatureF}°F, {weather1.Conditions}
            📍 {city2}: {weather2.TemperatureF}°F, {weather2.Conditions}
            
            🌡️ {warmer} is {tempDiff}°F warmer.
            """;
    }

    private WeatherData GetWeatherData(string city)
    {
        if (MockWeatherData.TryGetValue(city.Trim(), out var weather))
            return weather;

        var random = new Random(city.GetHashCode());
        return new WeatherData(
            city,
            random.Next(30, 80),
            new[] { "Partly cloudy", "Sunny", "Overcast", "Clear" }[random.Next(4)],
            random.Next(40, 90),
            random.Next(5, 20)
        );
    }

    private static double ToCelsius(int fahrenheit) => (fahrenheit - 32) * 5.0 / 9.0;

    private record WeatherData(string City, int TemperatureF, string Conditions, int Humidity, int WindMph);
}
