namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateManifestHeaderValidation
{
    public static void AppendErrors(UpdateManifest manifest, List<string> errors)
    {
        if (manifest.SchemaVersion != 1)
            errors.Add("schemaVersion must be 1");
        if (string.IsNullOrWhiteSpace(manifest.AppId)
            || !UpdateManifestValidationPatterns.AppId.IsMatch(manifest.AppId))
        {
            errors.Add("appId must contain only letters, digits, '.', '_' or '-'");
        }

        if (string.IsNullOrWhiteSpace(manifest.DisplayName))
            errors.Add("displayName is required");
        if (!UpdateVersionComparer.IsValid(manifest.Version))
            errors.Add("version must be a Novolis package version");
        if (manifest.PublishedAt == default || manifest.PublishedAt.Offset != TimeSpan.Zero)
            errors.Add("publishedAt must be a UTC timestamp");
    }

    public static void AppendMinimumVersionErrors(UpdateManifest manifest, List<string> errors)
    {
        if (manifest.MinimumVersion is null)
            return;

        if (!UpdateVersionComparer.IsValid(manifest.MinimumVersion))
        {
            errors.Add("minimumVersion must be a Novolis package version");
            return;
        }

        if (!UpdateVersionComparer.IsValid(manifest.Version))
            return;

        if (UpdateVersionComparer.Compare(manifest.MinimumVersion, manifest.Version) > 0)
            errors.Add("minimumVersion cannot be newer than version");
    }
}