using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Humanizer;

namespace SkyCD.Plugin.FileFormat.CDCat.Parsing;

/// <summary>
/// Parses CdCat size representations into 64-bit integer byte counts.
/// </summary>
public static partial class CdCatSizeParser
{
    private static readonly Regex SizeRegex = SizePattern();

    public static long ParseSizeBytes(string? sizeString)
    {
        if (string.IsNullOrWhiteSpace(sizeString))
        {
            return 0L;
        }

        var trimmed = sizeString.Trim();

        // Direct integer parse attempt
        if (long.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var directBytes))
        {
            return directBytes >= 0 ? directBytes : 0L;
        }

        var match = SizeRegex.Match(trimmed);
        if (!match.Success)
        {
            return 0L;
        }

        var numberPart = match.Groups["num"].Value.Replace(',', '.');
        var unit = match.Groups["unit"].Value.ToLowerInvariant() switch
        {
            "kb" or "kib" or "k" => "KB",
            "mb" or "mib" or "m" => "MB",
            "gb" or "gib" or "g" => "GB",
            "tb" or "tib" or "t" => "TB",
            _ => "B"
        };

        if (!ByteSize.TryParse($"{numberPart} {unit}", CultureInfo.InvariantCulture, out var size))
        {
            return 0L;
        }

        var calculated = size.Bytes;
        if (calculated >= long.MaxValue)
        {
            return long.MaxValue;
        }

        return (long)Math.Round(calculated, MidpointRounding.AwayFromZero);
    }

    [GeneratedRegex(@"^(?<num>[\d\.\,]+)\s*(?<unit>[a-zA-Z]*)$", RegexOptions.Compiled)]
    private static partial Regex SizePattern();
}
