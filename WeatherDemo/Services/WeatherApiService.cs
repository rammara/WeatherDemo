using WeatherDemo.Models;

namespace WeatherDemo.Services;

public interface IWeatherService
{
    Task<ForecastResponse?> GetForecastAsync(double lat, double lon, int days = 3, CancellationToken cancellationToken = default);
}