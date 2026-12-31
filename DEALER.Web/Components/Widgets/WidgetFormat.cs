using System.Globalization;

namespace DEALER.Web.Components.Widgets;

/// <summary>Shared formatting helpers for dashboard widgets (Taka / numbers / dates).</summary>
public static class WidgetFormat
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static string Money(double value) =>
        "৳" + value.ToString("N0", Culture);

    public static string Money(double value, bool compact)
    {
        if (!compact)
        {
            return Money(value);
        }

        double abs = Math.Abs(value);
        if (abs >= 10_000_000)
        {
            return "৳" + (value / 10_000_000).ToString("N2", Culture) + " Cr";
        }

        if (abs >= 100_000)
        {
            return "৳" + (value / 100_000).ToString("N2", Culture) + " L";
        }

        if (abs >= 1_000)
        {
            return "৳" + (value / 1_000).ToString("N1", Culture) + " K";
        }

        return "৳" + value.ToString("N0", Culture);
    }

    public static string? Trend(double current, double previous, string suffix = "আগের তুলনায়")
    {
        if (previous == 0)
        {
            return null;
        }

        double pct = (current - previous) / Math.Abs(previous) * 100;
        string sign = pct >= 0 ? "+" : string.Empty;
        return $"{sign}{pct.ToString("0.0", Culture)}% {suffix}";
    }

    public static string Number(double value) => value.ToString("N0", Culture);

    public static string Number(int value) => value.ToString("N0", Culture);

    public static string ShortDate(DateTime date) => date.ToString("dd MMM", Culture);

    public static string Date(DateTime date) => date.ToString("dd MMM yyyy", Culture);

    public static string Time(DateTime date) => date.ToString("hh:mm tt", Culture);
}
