using WeatherDemo.Services;
using WeatherDemo.Models; 

var builder = WebApplication.CreateSlimBuilder(args); 

builder.Services.Configure<WeatherApiOptions>(
    builder.Configuration.GetSection("WeatherApi"));

builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    var options = builder.Configuration.GetSection("WeatherApi").Get<WeatherApiOptions>();
    client.BaseAddress = new Uri(options?.BaseUrl ?? "http://api.weatherapi.com/v1/");
});


builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Add(WeatherApiJsonContext.Default);
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/weather", async (IWeatherService weatherService, double lat, double lon, CancellationToken ct) =>
{
    try
    {
        var forecast = await weatherService.GetForecastAsync(lat, lon, 3, ct);
        return forecast is not null ? Results.Ok(forecast) : Results.NotFound();
    }
    catch (HttpRequestException)
    {
        return Results.StatusCode(503);
    }
});

app.Run();