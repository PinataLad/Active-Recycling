using System;
using System.Globalization;

public static class NumberFormatter
{
    // Index = number of "thousands" groups. 1,000 = group 1 = "K", 1,000,000 = group 2 = "M", etc.
    private static readonly string[] suffixes =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string Format(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value)) return "???";
        if (value < 0) return "-" + Format(-value);

        // Under 1,000: show a whole number, no suffix
        if (value < 1000) return Math.Floor(value).ToString("0", CultureInfo.InvariantCulture);

        int group = (int)Math.Floor(Math.Log10(value) / 3);
        double scaled = value / Math.Pow(1000, group);

        // Safety net for floating point error right at a boundary
        if (scaled >= 1000)
        {
            scaled /= 1000;
            group++;
        }

        // Past the end of the suffix list: fall back to scientific notation
        if (group >= suffixes.Length)
        {
            return value.ToString("0.00e+0", CultureInfo.InvariantCulture);
        }

        // Truncate to 2 decimals instead of rounding, so 999,999 shows as 999.99K, not 1000.00K.
        // The tiny + 0.000001 cancels floating point error (1.15 * 100 can come out as 114.99999...)
        double truncated = Math.Floor(scaled * 100 + 0.000001) / 100;
        return truncated.ToString("0.00", CultureInfo.InvariantCulture) + suffixes[group];
    }

    public static string FormatMoney(double value)
    {
        return "$" + Format(value);
    }

    // Multipliers need decimals at small sizes (1.05x), but should abbreviate when huge
    public static string FormatMultiplier(double value)
    {
        if (value < 1000) return value.ToString("0.00", CultureInfo.InvariantCulture) + "x";
        return Format(value) + "x";
    }
}