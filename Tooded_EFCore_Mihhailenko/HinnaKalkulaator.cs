using System.Globalization;
using System.Text.RegularExpressions;

namespace Tooded_EFCore;

public static class HinnaKalkulaator
{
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
