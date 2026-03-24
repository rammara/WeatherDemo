using Microsoft.Extensions.Options;
using WeatherDemo.Models;

namespace WeatherDemo.Services;

public class WeatherService(HttpClient httpClient, IOptions<WeatherApiOptions> options) : IWeatherService
{
    private readonly WeatherApiOptions _options = options.Value;

    public async Task<ForecastResponse?> GetForecastAsync(double lat, double lon, int days = 3, CancellationToken cancellationToken = default)
    {
        var url = $"forecast.json?key={_options.ApiKey}&q={lat},{lon}&days={days}";
        var response = await httpClient.GetFromJsonAsync(url, WeatherApiJsonContext.Default.ForecastResponse, cancellationToken);
        return response;
    }
}

public class WeatherApiOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "http://api.weatherapi.com/v1/";
}