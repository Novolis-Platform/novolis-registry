using System.Globalization;

namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateVersionParser
{
    public static ParsedUpdateVersion Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new FormatException("An update version is required.");

        var normalized = value.Trim();
        if (normalized.StartsWith('v'))
            normalized = normalized[1..];

        normalized = StripBuildMetadata(normalized);
        var (numberPart, preRelease) = SplitPreRelease(normalized);
        var numbers = ParseNumberParts(value, numberPart);
        ValidatePreRelease(value, preRelease);
        return new ParsedUpdateVersion(numbers, preRelease);
    }

    static string StripBuildMetadata(string normalized)
    {
        var buildSeparator = normalized.IndexOf('+');
        return buildSeparator >= 0 ? normalized[..buildSeparator] : normalized;
    }

    static (string NumberPart, string? PreRelease) SplitPreRelease(string normalized)
    {
        var preReleaseSeparator = normalized.IndexOf('-');
        if (preReleaseSeparator < 0)
            return (normalized, null);

        return (
            normalized[..preReleaseSeparator],
            normalized[(preReleaseSeparator + 1)..]);
    }

    static int[] ParseNumberParts(string? original, string numberPart)
    {
        var numberParts = numberPart.Split('.', StringSplitOptions.None);
        if (numberParts.Length is < 3 or > 4
            || numberParts.Any(part => part.Length == 0
                || !part.All(char.IsAsciiDigit)
                || (part.Length > 1 && part[0] == '0')))
        {
            throw new FormatException($"'{original}' is not a Novolis package version.");
        }

        var numbers = numberParts
            .Select(part => int.Parse(part, CultureInfo.InvariantCulture))
            .ToArray();
        if (numbers[0] < 2000)
            throw new FormatException($"'{original}' is not a Novolis package version.");

        return numbers;
    }

    static void ValidatePreRelease(string? original, string? preRelease)
    {
        if (preRelease is null)
            return;

        if (preRelease.Length == 0
            || preRelease.Split('.').Any(part => part.Length == 0
                || !part.All(character => char.IsAsciiLetterOrDigit(character) || character == '-')))
        {
            throw new FormatException($"'{original}' has an invalid prerelease label.");
        }
    }
}