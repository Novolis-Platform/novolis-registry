namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateManifestUriValidation
{
    public static void AppendHttps(Uri? uri, string name, List<string> errors)
    {
        if (uri is null
            || !uri.IsAbsoluteUri
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add($"{name} must be an absolute HTTPS URI");
        }
    }
}