using System.Text.Json.Serialization;

namespace WeatherDemo.Models;

public record ForecastResponse(
    [property: JsonPropertyName("location")] Location Location,
    [property: JsonPropertyName("current")] Current Current,
    [property: JsonPropertyName("forecast")] Forecast Forecast
);

public record Location(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("region")] string Region,
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("lat")] double Lat,
    [property: JsonPropertyName("lon")] double Lon,
    [property: JsonPropertyName("tz_id")] string TzId,
    [property: JsonPropertyName("localtime_epoch")] long LocalTimeEpoch,
    [property: JsonPropertyName("localtime")] string LocalTime
);

public record Current(
    [property: JsonPropertyName("last_updated_epoch")] long LastUpdatedEpoch,
    [property: JsonPropertyName("last_updated")] string LastUpdated,
    [property: JsonPropertyName("temp_c")] double TempC,
    [property: JsonPropertyName("temp_f")] double TempF,
    [property: JsonPropertyName("is_day")] int IsDay,
    [property: JsonPropertyName("condition")] Condition Condition,
    [property: JsonPropertyName("wind_mph")] double WindMph,
    [property: JsonPropertyName("wind_kph")] double WindKph,
    [property: JsonPropertyName("wind_degree")] int WindDegree,
    [property: JsonPropertyName("wind_dir")] string WindDir,
    [property: JsonPropertyName("pressure_mb")] double PressureMb,
    [property: JsonPropertyName("pressure_in")] double PressureIn,
    [property: JsonPropertyName("precip_mm")] double PrecipMm,
    [property: JsonPropertyName("precip_in")] double PrecipIn,
    [property: JsonPropertyName("humidity")] int Humidity,
    [property: JsonPropertyName("cloud")] int Cloud,
    [property: JsonPropertyName("feelslike_c")] double FeelslikeC,
    [property: JsonPropertyName("feelslike_f")] double FeelslikeF,
    [property: JsonPropertyName("windchill_c")] double WindchillC,
    [property: JsonPropertyName("windchill_f")] double WindchillF,
    [property: JsonPropertyName("heatindex_c")] double HeatindexC,
    [property: JsonPropertyName("heatindex_f")] double HeatindexF,
    [property: JsonPropertyName("dewpoint_c")] double DewpointC,
    [property: JsonPropertyName("dewpoint_f")] double DewpointF,
    [property: JsonPropertyName("vis_km")] double VisKm,
    [property: JsonPropertyName("vis_miles")] double VisMiles,
    [property: JsonPropertyName("uv")] double Uv,
    [property: JsonPropertyName("gust_mph")] double GustMph,
    [property: JsonPropertyName("gust_kph")] double GustKph
);

public record Condition(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("icon")] string Icon,
    [property: JsonPropertyName("code")] int Code
);

public record Forecast(
    [property: JsonPropertyName("forecastday")] List<ForecastDay> ForecastDays
);

public record ForecastDay(
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("date_epoch")] long DateEpoch,
    [property: JsonPropertyName("day")] Day Day,
    [property: JsonPropertyName("astro")] Astro Astro,
    [property: JsonPropertyName("hour")] List<Hour> Hours
);

public record Day(
    [property: JsonPropertyName("maxtemp_c")] double MaxTempC,
    [property: JsonPropertyName("maxtemp_f")] double MaxTempF,
    [property: JsonPropertyName("mintemp_c")] double MinTempC,
    [property: JsonPropertyName("mintemp_f")] double MinTempF,
    [property: JsonPropertyName("avgtemp_c")] double AvgTempC,
    [property: JsonPropertyName("avgtemp_f")] double AvgTempF,
    [property: JsonPropertyName("maxwind_mph")] double MaxWindMph,
    [property: JsonPropertyName("maxwind_kph")] double MaxWindKph,
    [property: JsonPropertyName("totalprecip_mm")] double TotalPrecipMm,
    [property: JsonPropertyName("totalprecip_in")] double TotalPrecipIn,
    [property: JsonPropertyName("totalsnow_cm")] double TotalSnowCm,
    [property: JsonPropertyName("avgvis_km")] double AvgVisKm,
    [property: JsonPropertyName("avgvis_miles")] double AvgVisMiles,
    [property: JsonPropertyName("avghumidity")] double AvgHumidity,
    [property: JsonPropertyName("daily_will_it_rain")] int DailyWillItRain,
    [property: JsonPropertyName("daily_chance_of_rain")] int DailyChanceOfRain,
    [property: JsonPropertyName("daily_will_it_snow")] int DailyWillItSnow,
    [property: JsonPropertyName("daily_chance_of_snow")] int DailyChanceOfSnow,
    [property: JsonPropertyName("condition")] Condition Condition,
    [property: JsonPropertyName("uv")] double Uv
);

public record Astro(
    [property: JsonPropertyName("sunrise")] string Sunrise,
    [property: JsonPropertyName("sunset")] string Sunset,
    [property: JsonPropertyName("moonrise")] string Moonrise,
    [property: JsonPropertyName("moonset")] string Moonset,
    [property: JsonPropertyName("moon_phase")] string MoonPhase,
    [property: JsonPropertyName("moon_illumination")] int MoonIllumination,
    [property: JsonPropertyName("is_moon_up")] int IsMoonUp,
    [property: JsonPropertyName("is_sun_up")] int IsSunUp
);

public record Hour(
    [property: JsonPropertyName("time_epoch")] long TimeEpoch,
    [property: JsonPropertyName("time")] string Time,
    [property: JsonPropertyName("temp_c")] double TempC,
    [property: JsonPropertyName("temp_f")] double TempF,
    [property: JsonPropertyName("is_day")] int IsDay,
    [property: JsonPropertyName("condition")] Condition Condition,
    [property: JsonPropertyName("wind_mph")] double WindMph,
    [property: JsonPropertyName("wind_kph")] double WindKph,
    [property: JsonPropertyName("wind_degree")] int WindDegree,
    [property: JsonPropertyName("wind_dir")] string WindDir,
    [property: JsonPropertyName("pressure_mb")] double PressureMb,
    [property: JsonPropertyName("pressure_in")] double PressureIn,
    [property: JsonPropertyName("precip_mm")] double PrecipMm,
    [property: JsonPropertyName("precip_in")] double PrecipIn,
    [property: JsonPropertyName("snow_cm")] double SnowCm,
    [property: JsonPropertyName("humidity")] int Humidity,
    [property: JsonPropertyName("cloud")] int Cloud,
    [property: JsonPropertyName("feelslike_c")] double FeelslikeC,
    [property: JsonPropertyName("feelslike_f")] double FeelslikeF,
    [property: JsonPropertyName("windchill_c")] double WindchillC,
    [property: JsonPropertyName("windchill_f")] double WindchillF,
    [property: JsonPropertyName("heatindex_c")] double HeatindexC,
    [property: JsonPropertyName("heatindex_f")] double HeatindexF,
    [property: JsonPropertyName("dewpoint_c")] double DewpointC,
    [property: JsonPropertyName("dewpoint_f")] double DewpointF,
    [property: JsonPropertyName("will_it_rain")] int WillItRain,
    [property: JsonPropertyName("chance_of_rain")] int ChanceOfRain,
    [property: JsonPropertyName("will_it_snow")] int WillItSnow,
    [property: JsonPropertyName("chance_of_snow")] int ChanceOfSnow,
    [property: JsonPropertyName("vis_km")] double VisKm,
    [property: JsonPropertyName("vis_miles")] double VisMiles,
    [property: JsonPropertyName("gust_mph")] double GustMph,
    [property: JsonPropertyName("gust_kph")] double GustKph,
    [property: JsonPropertyName("uv")] double Uv
);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ForecastResponse))]
[JsonSerializable(typeof(Location))]
[JsonSerializable(typeof(Current))]
[JsonSerializable(typeof(Condition))]
[JsonSerializable(typeof(Forecast))]
[JsonSerializable(typeof(ForecastDay))]
[JsonSerializable(typeof(Day))]
[JsonSerializable(typeof(Astro))]
[JsonSerializable(typeof(Hour))]
internal partial class WeatherApiJsonContext : JsonSerializerContext { }