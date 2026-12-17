using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HavaDurumuMvc.Models;

public sealed class WeatherViewModel
{
    [Display(Name = "Şehir")]
    public string City { get; set; } = "İstanbul";

    public string SelectedCity { get; set; } = HazirSehirler.Varsayilan;

    public string? Country { get; set; }
    public double TemperatureC { get; set; }
    public double FeelsLikeC { get; set; }
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public string Description { get; set; } = "";
    public string? Icon { get; set; }
    public string? ErrorMessage { get; set; }
    public string? NoticeMessage { get; set; }
    public bool IsDemo { get; set; }
    public string TemperatureText => $"{TemperatureC:0}°";

    public string WeatherSymbol
    {
        get
        {
            var kod = Icon is { Length: >= 2 } ? Icon[..2] : null;
            var aciklama = Description.ToLowerInvariant();
            return kod switch
            {
                "01" => "☀️",
                "02" => "⛅",
                "03" or "04" => "☁️",
                "09" or "10" => "🌧️",
                "11" => "⛈️",
                "13" => "❄️",
                "50" => "🌫️",
                _ when aciklama.Contains("yağmur") => "🌧️",
                _ when aciklama.Contains("kar") => "❄️",
                _ when aciklama.Contains("parçalı") || aciklama.Contains("az bulut") => "⛅",
                _ when aciklama.Contains("bulut") => "☁️",
                _ => "☀️"
            };
        }
    }
}

public sealed class OpenWeatherResponse
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("sys")] public WeatherSys Sys { get; set; } = new();
    [JsonPropertyName("main")] public WeatherMain Main { get; set; } = new();
    [JsonPropertyName("wind")] public WeatherWind Wind { get; set; } = new();
    [JsonPropertyName("weather")] public List<WeatherCondition> Weather { get; set; } = [];
}
public sealed class WeatherSys { [JsonPropertyName("country")] public string? Country { get; set; } }
public sealed class WeatherMain
{
    [JsonPropertyName("temp")] public double Temp { get; set; }
    [JsonPropertyName("feels_like")] public double FeelsLike { get; set; }
    [JsonPropertyName("humidity")] public int Humidity { get; set; }
}
public sealed class WeatherWind { [JsonPropertyName("speed")] public double Speed { get; set; } }
public sealed class WeatherCondition
{
    [JsonPropertyName("description")] public string Description { get; set; } = "";
    [JsonPropertyName("icon")] public string? Icon { get; set; }
}
