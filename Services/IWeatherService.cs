using HavaDurumuMvc.Models;

namespace HavaDurumuMvc.Services;

public interface IWeatherService
{
    Task<WeatherViewModel> GetCurrentAsync(string city, CancellationToken cancellationToken = default);
}
