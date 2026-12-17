using HavaDurumuMvc.Models;
using HavaDurumuMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HavaDurumuMvc.Controllers;

public sealed class WeatherController(IWeatherService weatherService, ILogger<WeatherController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? city, CancellationToken cancellationToken = default)
    {
        var secilenSehir = HazirSehirler.Bul(city) ?? HazirSehirler.Varsayilan;
        logger.LogInformation("Hava durumu sorgusu: {City}", secilenSehir);

        var model = await weatherService.GetCurrentAsync(secilenSehir, cancellationToken);
        model.SelectedCity = secilenSehir;
        return View(model);
    }
}
