using System.Globalization;
using System.Text.RegularExpressions;

namespace Tooded_EFCore;

public static class HinnaKalkulaator
{
    public static decimal ArvutaLopphind(decimal uhikuHind, int kogus, int allahindlusProtsent = 0)
    {
        if (uhikuHind < 0)
            throw new ArgumentException("Hind ei tohi olla negatiivne.", nameof(uhikuHind));
        if (kogus <= 0)
            throw new ArgumentException("Kogus peab olema positiivne.", nameof(kogus));
        if (allahindlusProtsent < 0 || allahindlusProtsent > 100)
            throw new ArgumentOutOfRangeException(nameof(allahindlusProtsent));

        decimal summa = uhikuHind * kogus;
        decimal allahindlus = summa * allahindlusProtsent / 100m;
        return Math.Round(summa - allahindlus, 2);
    }

    public static decimal LisaKaibemaks(decimal netohind, int maksumaarProtsent)
    {
        if (netohind < 0)
            throw new ArgumentException("Hind ei tohi olla negatiivne.", nameof(netohind));
        if (maksumaarProtsent < 0 || maksumaarProtsent > 100)
            throw new ArgumentOutOfRangeException(nameof(maksumaarProtsent));

        decimal kaibemaks = netohind * maksumaarProtsent / 100m;
        return Math.Round(netohind + kaibemaks, 2);
    }

    public static string? ArvutaUhikuHind(Toode t)
    {
        var matches = Regex.Matches(t.Toodenimetus, @"(?<![\d.,])(?<n>\d+(?:[.,]\d+)?)\s*(?<u>kg|ml|g|l|tk)(?![\p{L}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (matches.Count == 0)
            return t.Uhik.ToLowerInvariant() is "kg" or "l" or "tk" ? $"{t.Hind:N2} €/{t.Uhik}" : null;
        var m = matches[^1];
        // A package with gross/drained weights needs an explicit model field; do not guess.
        if (matches.Count > 1 && t.Toodenimetus.Contains('/')) return null;
        if (!decimal.TryParse(m.Groups["n"].Value.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal kogus) || kogus <= 0) return null;
        var multiplier = Regex.Match(t.Toodenimetus[..m.Index], @"(?<n>\d+)\s*[x×]\s*$", RegexOptions.IgnoreCase);
        if (multiplier.Success)
        {
            if (!decimal.TryParse(multiplier.Groups["n"].Value, out decimal count) || count <= 0) return null;
            kogus *= count;
        }
        string uhik = m.Groups["u"].Value.ToLowerInvariant();
        if (uhik == "g") { kogus /= 1000; uhik = "kg"; }
        else if (uhik == "ml") { kogus /= 1000; uhik = "l"; }
        decimal hind;
        try { hind = t.Hind / kogus; }
        catch (OverflowException) { return null; }
        return $"{hind:N2} €/{uhik}";
    }
}
