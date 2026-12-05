using System.Text.RegularExpressions;

namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateManifestValidationPatterns
{
    internal static readonly Regex AppId =
        new("^[A-Za-z0-9][A-Za-z0-9._-]{1,127}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    internal static readonly Regex Sha256 =
        new("^[0-9a-fA-F]{64}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
}