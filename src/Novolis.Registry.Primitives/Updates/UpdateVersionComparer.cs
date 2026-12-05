using System.Globalization;

namespace Novolis.Registry.Primitives.Updates;

/// <summary>Compares Novolis package versions (<c>YEAR.MAJOR.RELEASE[.BUILD]</c>) with optional prerelease labels.</summary>
public static class UpdateVersionComparer
{
    /// <summary>Compares two supported versions.</summary>
    public static int Compare(string? left, string? right)
    {
        var leftVersion = Parse(left);
        var rightVersion = Parse(right);

        for (var index = 0; index < Math.Max(leftVersion.Numbers.Count, rightVersion.Numbers.Count); index++)
        {
            var leftNumber = index < leftVersion.Numbers.Count ? leftVersion.Numbers[index] : 0;
            var rightNumber = index < rightVersion.Numbers.Count ? rightVersion.Numbers[index] : 0;
            var numberComparison = leftNumber.CompareTo(rightNumber);
            if (numberComparison != 0)
                return numberComparison;
        }

        if (leftVersion.PreRelease is null && rightVersion.PreRelease is null)
            return 0;
        if (leftVersion.PreRelease is null)
            return 1;
        if (rightVersion.PreRelease is null)
            return -1;

        return UpdateVersionPreReleaseComparer.CompareIdentifiers(
            leftVersion.PreRelease,
            rightVersion.PreRelease);
    }

    /// <summary>Returns whether a version is a Novolis <c>YEAR.MAJOR.RELEASE[.BUILD]</c> version or preview label.</summary>
    public static bool IsValid(string? value)
    {
        try
        {
            _ = Parse(value);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Parses a supported version and throws for malformed input.</summary>
    public static ParsedUpdateVersion Parse(string? value) =>
        UpdateVersionParser.Parse(value);
}

