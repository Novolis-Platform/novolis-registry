namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateManifestArtifactValidation
{
    public static void AppendErrors(
        UpdateArtifact? artifact,
        int index,
        HashSet<string> names,
        HashSet<string> identities,
        List<string> errors)
    {
        if (artifact is null)
        {
            errors.Add($"artifacts[{index}] is required");
            return;
        }

        var prefix = $"artifacts[{index}]";
        AppendNameErrors(artifact, prefix, names, errors);
        UpdateManifestUriValidation.AppendHttps(artifact.DownloadUri, $"{prefix}.downloadUri", errors);
        AppendPayloadErrors(artifact, prefix, errors);
        AppendTargetErrors(artifact, prefix, identities, errors);
    }

    static void AppendNameErrors(
        UpdateArtifact artifact,
        string prefix,
        HashSet<string> names,
        List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(artifact.Name)
            || artifact.Name.Contains('/', StringComparison.Ordinal)
            || artifact.Name.Contains('\\', StringComparison.Ordinal)
            || artifact.Name.Contains("..", StringComparison.Ordinal))
        {
            errors.Add($"{prefix}.name must be a safe basename");
        }
        else if (!names.Add(artifact.Name))
        {
            errors.Add($"{prefix}.name is duplicated");
        }
    }

    static void AppendPayloadErrors(UpdateArtifact artifact, string prefix, List<string> errors)
    {
        if (artifact.Length <= 0)
            errors.Add($"{prefix}.length must be greater than zero");
        if (string.IsNullOrWhiteSpace(artifact.Sha256)
            || !UpdateManifestValidationPatterns.Sha256.IsMatch(artifact.Sha256))
        {
            errors.Add($"{prefix}.sha256 must be 64 hexadecimal characters");
        }
    }

    static void AppendTargetErrors(
        UpdateArtifact artifact,
        string prefix,
        HashSet<string> identities,
        List<string> errors)
    {
        if (artifact.Target is null)
        {
            errors.Add($"{prefix}.target is required");
            return;
        }

        if (artifact.Target.Platform != UpdateArtifactPlatformRules.PlatformFor(artifact.Kind))
            errors.Add($"{prefix}.target.platform does not match kind");
        if (artifact.Target.RuntimeIdentifier?.Contains('/', StringComparison.Ordinal) == true
            || artifact.Target.RuntimeIdentifier?.Contains('\\', StringComparison.Ordinal) == true)
        {
            errors.Add($"{prefix}.target.runtimeIdentifier is invalid");
        }

        var identity =
            $"{artifact.Kind}|{artifact.Target.Platform}|{artifact.Target.RuntimeIdentifier}|{artifact.Target.Architecture}";
        if (!identities.Add(identity))
            errors.Add($"{prefix} duplicates another target");
    }
}