using System.Globalization;

namespace ProductManagementPanel.Helpers;

/// <summary>
/// Display formatting helpers. Dates follow the current request culture
/// (Turkish or English) so they localize with the language switch, while
/// prices stay in Turkish Lira (₺) since that is the actual currency.
/// These are for rendering only — never for model binding.
/// </summary>
public static class FormatExtensions
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Formats as Turkish Lira, e.g. "24,99 ₺".</summary>
    public static string ToTl(this decimal value) => value.ToString("C", Tr);

    /// <summary>Short date in the current culture (e.g. "05 Tem 2026" / "05 Jul 2026").</summary>
    public static string ToLocalDate(this DateTime value) =>
        value.ToLocalTime().ToString("dd MMM yyyy", CultureInfo.CurrentUICulture);

    /// <summary>Date + time in the current culture.</summary>
    public static string ToLocalDateTime(this DateTime value) =>
        value.ToLocalTime().ToString("g", CultureInfo.CurrentUICulture);
}
