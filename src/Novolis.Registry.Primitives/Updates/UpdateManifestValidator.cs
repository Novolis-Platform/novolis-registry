namespace Novolis.Registry.Primitives.Updates;

/// <summary>Validates standalone update manifests before they are consumed.</summary>
public static class UpdateManifestValidator
{
    /// <summary>Returns deterministic validation errors without throwing.</summary>
    public static IReadOnlyList<string> Validate(UpdateManifest? manifest)
    {
        var errors = new List<string>();
        if (manifest is null)
        {
            errors.Add("manifest is required");
            return errors;
        }

        UpdateManifestHeaderValidation.AppendErrors(manifest, errors);
        UpdateManifestProvenanceValidation.AppendErrors(manifest, errors);
        UpdateManifestHeaderValidation.AppendMinimumVersionErrors(manifest, errors);
        AppendArtifactListErrors(manifest, errors);
        return errors;
    }

    /// <summary>Validates a manifest and throws one exception containing all failures.</summary>
    public static void ValidateOrThrow(UpdateManifest manifest)
    {
        var errors = Validate(manifest);
        if (errors.Count != 0)
            throw new UpdateManifestValidationException(errors);
    }

    static void AppendArtifactListErrors(UpdateManifest manifest, List<string> errors)
    {
        if (manifest.Artifacts is null || manifest.Artifacts.Count == 0)
        {
            errors.Add("artifacts must contain at least one item");
            return;
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var identities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < manifest.Artifacts.Count; index++)
        {
            UpdateManifestArtifactValidation.AppendErrors(
                manifest.Artifacts[index],
                index,
                names,
                identities,
                errors);
        }
    }
}