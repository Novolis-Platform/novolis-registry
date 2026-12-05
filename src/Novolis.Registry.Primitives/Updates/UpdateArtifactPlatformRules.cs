namespace Novolis.Registry.Primitives.Updates;

internal static class UpdateArtifactPlatformRules
{
    public static UpdatePlatform PlatformFor(UpdateArtifactKind kind) => kind switch
    {
        UpdateArtifactKind.WindowsInstaller or UpdateArtifactKind.WindowsPortable =>
            UpdatePlatform.Windows,
        UpdateArtifactKind.LinuxTarGz => UpdatePlatform.Linux,
        UpdateArtifactKind.AndroidApk => UpdatePlatform.Android,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };
}