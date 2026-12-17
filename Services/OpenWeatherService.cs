using System.Net;
using System.Net.Http.Json;
using HavaDurumuMvc.Models;

namespace HavaDurumuMvc.Services;

public sealed class OpenWeatherService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenWeatherService> logger) : IWeatherService
{
    public async Task<WeatherViewModel> GetCurrentAsync(string city, CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["OpenWeather:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return DemoWeather(city);

        var url = $"data/2.5/weather?q={Uri.EscapeDataString(city + ",TR")}&appid={Uri.EscapeDataString(apiKey)}&units=metric&lang=tr";
        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return new WeatherViewModel { City = city, ErrorMessage = "Bu şehir bulunamadı. Şehir adını kontrol edip yeniden deneyin." };
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return DemoWeather(city, "API anahtarı OpenWeather tarafından kabul edilmedi. Şimdilik örnek hava durumu gösteriliyor.");
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<OpenWeatherResponse>(cancellationToken: cancellationToken);
            if (data is null)
                return new WeatherViewModel { City = city, ErrorMessage = "Hava durumu yanıtı okunamadı. Lütfen yeniden deneyin." };

            var condition = data.Weather.FirstOrDefault();
            return new WeatherViewModel
            {
                City = data.Name, Country = data.Sys.Country, TemperatureC = data.Main.Temp,
                FeelsLikeC = data.Main.FeelsLike, Humidity = data.Main.Humidity,
                WindSpeed = data.Wind.Speed, Description = condition?.Description ?? "Bilgi yok", Icon = condition?.Icon
            };
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "OpenWeather isteği başarısız oldu.");
            return DemoWeather(city, "Hava durumu servisine ulaşılamadı. Şimdilik örnek hava durumu gösteriliyor.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return DemoWeather(city, "Hava durumu servisi zamanında yanıt vermedi. Şimdilik örnek hava durumu gösteriliyor.");
        }
    }

    private static readonly Dictionary<string, (double Sicaklik, double Hissedilen, int Nem, double Ruzgar, string Durum)> OrnekVeriler = new()
    {
        ["İstanbul"] = (14, 13, 72, 4.1, "Parçalı bulutlu"),
        ["Ankara"]   = (6, 3, 55, 2.8, "Açık"),
        ["İzmir"]    = (17, 17, 63, 3.5, "Az bulutlu"),
        ["Antalya"]  = (21, 21, 58, 2.2, "Açık"),
        ["Trabzon"]  = (11, 10, 81, 1.9, "Hafif yağmur"),
    };

    private static WeatherViewModel DemoWeather(string city, string? notice = null)
    {
        if (!OrnekVeriler.TryGetValue(city, out var o))
            o = (22, 23, 48, 3.2, "Açık");
        return new WeatherViewModel
        {
            City = city, Country = "TR", TemperatureC = o.Sicaklik, FeelsLikeC = o.Hissedilen,
            Humidity = o.Nem, WindSpeed = o.Ruzgar, Description = $"{o.Durum} (örnek veri)",
            IsDemo = true, NoticeMessage = notice
        };
    }
}
