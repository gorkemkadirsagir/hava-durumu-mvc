using System.Globalization;

namespace HavaDurumuMvc.Models;

public static class HazirSehirler
{
    private static readonly StringComparer TurkceKarsilastirma =
        StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);

    public static readonly IReadOnlyList<string> Liste = ["İstanbul", "Ankara", "İzmir", "Antalya", "Trabzon"];

    public static string Varsayilan => Liste[0];

    public static string? Bul(string? sehir)
    {
        if (string.IsNullOrWhiteSpace(sehir))
            return null;
        var aranan = sehir.Trim();
        return Liste.FirstOrDefault(s => TurkceKarsilastirma.Equals(s, aranan));
    }
}
