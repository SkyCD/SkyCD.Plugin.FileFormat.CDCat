using System;
using System.Globalization;
using System.Text.RegularExpressions;
using SkyCD.Text.Formatting;

namespace SkyCD.Plugin.FileFormat.CDCat.Parsing;

/// <summary>
/// Parses CdCat size representations into 64-bit integer byte counts.
/// </summary>
public static partial class CdCatSizeParser
{
    public static long ParseSizeBytes(string? sizeString)
    {
        var trimmed = sizeString?.Trim() ?? string.Empty;
        if (long.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var directBytes))
        {
            return Math.Max(0, directBytes);
        }

        var match = SizePattern().Match(trimmed);
        if (!match.Success)
        {
            return 0;
        }

        var amount = match.Groups["number"].Value.Replace(',', '.');
        return ByteSizeParser.TryParseBytes(amount, match.Groups["unit"].Value, out var bytes,
            rounding: MidpointRounding.AwayFromZero, clampOverflow: true, unknownUnitAsBytes: true)
            ? bytes
            : 0;
    }

    [GeneratedRegex(@"^(?<number>[\d.,]+)\s*(?<unit>[a-zA-Z]*)$")]
    private static partial Regex SizePattern();
}
