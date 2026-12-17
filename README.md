# Hava Durumu MVC

Seçilen şehrin güncel hava durumunu gösteren ASP.NET Core MVC uygulaması. Veriler OpenWeather API'sinden gelir.

![Hava durumu ekranı](docs/ekran.png)

## Öne çıkanlar

- `IWeatherService` arayüzü ve `HttpClient` ile ayrı servis katmanı
- Zaman aşımı, geçersiz anahtar ve bağlantı hatalarında anlaşılır mesaj
- API anahtarı yoksa örnek veriyle çalışma

## Teknolojiler

C#, .NET 10, ASP.NET Core MVC, OpenWeather API

## Çalıştırma

```powershell
dotnet run
```

Canlı veri için kendi OpenWeather anahtarınızı tanımlayın:

```powershell
dotnet user-secrets set "OpenWeather:ApiKey" "kendi-anahtariniz"
```
