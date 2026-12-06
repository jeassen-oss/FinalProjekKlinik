using System.Globalization;

namespace KlinikWeb.Helpers;

public static class WaktuHelper
{
    private static readonly CultureInfo Id = new("id-ID");
    private static readonly TimeZoneInfo Zona = CariZona();

    public static readonly string[] UrutanHari = { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" };
    private static readonly string[] NamaHariByDayOfWeek = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };

    private static TimeZoneInfo CariZona()
    {
        foreach (var id in new[] { "Asia/Jakarta", "SE Asia Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); } catch { /* coba berikutnya */ }
        }
        return TimeZoneInfo.Local;
    }

    /// <summary>Waktu sekarang di WIB, apa pun zona waktu server.</summary>
    public static DateTime Sekarang => TimeZoneInfo.ConvertTime(DateTime.UtcNow, Zona);
    public static DateOnly Hari => DateOnly.FromDateTime(Sekarang);

    public static string NamaHari(DateOnly tanggal) => NamaHariByDayOfWeek[(int)tanggal.DayOfWeek];

    /// <summary>Menyeragamkan nama hari di database (Indonesia/Inggris) ke nama hari Indonesia.</summary>
    public static string HariIndonesia(string? mentah)
    {
        var h = (mentah ?? "").Trim().ToLowerInvariant().Replace("'", "");
        return h switch
        {
            "senin" or "monday" => "Senin",
            "selasa" or "tuesday" => "Selasa",
            "rabu" or "wednesday" => "Rabu",
            "kamis" or "thursday" => "Kamis",
            "jumat" or "friday" => "Jumat",
            "sabtu" or "saturday" => "Sabtu",
            "minggu" or "ahad" or "sunday" => "Minggu",
            _ => string.IsNullOrWhiteSpace(mentah) ? "-" : mentah.Trim()
        };
    }

    public static int UrutHari(string? mentah)
    {
        var i = Array.IndexOf(UrutanHari, HariIndonesia(mentah));
        return i < 0 ? 99 : i;
    }

    public static bool CocokHari(string? hariJadwal, DateOnly tanggal)
        => HariIndonesia(hariJadwal) == NamaHari(tanggal);

    public static string Format(DateOnly tanggal) => tanggal.ToString("dddd, d MMMM yyyy", Id);
    public static string FormatPendek(DateOnly tanggal) => tanggal.ToString("d MMM yyyy", Id);
    public static string Jam(TimeOnly? jam) => jam.HasValue ? jam.Value.ToString("HH:mm") : "-";

    public static int Umur(DateOnly lahir)
    {
        var today = Hari;
        var umur = today.Year - lahir.Year;
        if (lahir > today.AddYears(-umur)) umur--;
        return umur;
    }
}
