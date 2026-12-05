namespace KlinikWeb.Models;

/// <summary>
/// Nilai status disimpan dalam bahasa Inggris (sesuai default 'Pending' di database),
/// tampilan ke pengguna memakai bahasa Indonesia lewat Label().
/// </summary>
public static class StatusJanji
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Rejected = "Rejected";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] Semua = { Pending, Confirmed, Rejected, Completed, Cancelled };

    // Status yang tidak lagi memakai kuota jadwal
    public static readonly string[] NonAktif = { Rejected, "Ditolak", Cancelled, "Canceled", "Dibatalkan" };

    public static string Normal(string? status) => (status ?? "").Trim().ToLowerInvariant() switch
    {
        "confirmed" or "dikonfirmasi" or "disetujui" or "approved" => Confirmed,
        "rejected" or "ditolak" => Rejected,
        "completed" or "selesai" or "done" => Completed,
        "cancelled" or "canceled" or "dibatalkan" => Cancelled,
        _ => Pending
    };

    public static string Label(string? status) => Normal(status) switch
    {
        Confirmed => "Dikonfirmasi",
        Rejected => "Ditolak",
        Completed => "Selesai",
        Cancelled => "Dibatalkan",
        _ => "Menunggu konfirmasi"
    };

    public static string Css(string? status) => Normal(status).ToLowerInvariant();
}
