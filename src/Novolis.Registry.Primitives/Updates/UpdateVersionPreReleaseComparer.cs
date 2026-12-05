using System.Globalization;

namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateVersionPreReleaseComparer
{
    public static int CompareIdentifiers(string left, string right)
    {
        var leftParts = left.Split('.');
        var rightParts = right.Split('.');
        for (var index = 0; index < Math.Max(leftParts.Length, rightParts.Length); index++)
        {
            if (index >= leftParts.Length)
                return -1;
            if (index >= rightParts.Length)
                return 1;

            var comparison = ComparePart(leftParts[index], rightParts[index]);
            if (comparison != 0)
                return comparison;
        }

        return 0;
    }

    static int ComparePart(string leftPart, string rightPart)
    {
        var leftNumeric = int.TryParse(
            leftPart,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out var leftNumber);
        var rightNumeric = int.TryParse(
            rightPart,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out var rightNumber);

        if (leftNumeric && rightNumeric)
            return leftNumber.CompareTo(rightNumber);

        if (leftNumeric != rightNumeric)
            return leftNumeric ? -1 : 1;

        return StringComparer.Ordinal.Compare(leftPart, rightPart);
    }
}