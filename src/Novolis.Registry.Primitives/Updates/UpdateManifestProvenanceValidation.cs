namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateManifestProvenanceValidation
{
    public static void AppendErrors(UpdateManifest manifest, List<string> errors)
    {
        if (manifest.Provenance is null)
        {
            errors.Add("provenance is required");
            return;
        }

        if (!string.Equals(manifest.AppId, manifest.Provenance.AppId, StringComparison.Ordinal))
            errors.Add("provenance.appId must match appId");
        UpdateManifestUriValidation.AppendHttps(manifest.Provenance.Repository, "provenance.repository", errors);
        UpdateManifestUriValidation.AppendHttps(manifest.Provenance.ReleaseUri, "provenance.releaseUri", errors);
        AppendTagErrors(manifest, errors);
    }

    static void AppendTagErrors(UpdateManifest manifest, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(manifest.Provenance!.Tag))
        {
            errors.Add("provenance.tag is required");
            return;
        }

        if (!UpdateVersionComparer.IsValid(manifest.Version))
            return;

        if (!UpdateVersionComparer.IsValid(manifest.Provenance.Tag))
        {
            errors.Add("provenance.tag must be a version or v-prefixed version");
            return;
        }

        if (UpdateVersionComparer.Compare(
                manifest.Version,
                manifest.Provenance.Tag.TrimStart('v')) != 0)
        {
            errors.Add("provenance.tag must identify version");
        }
    }
}