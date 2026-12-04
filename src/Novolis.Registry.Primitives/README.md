# Novolis.Registry.Primitives

Provider-neutral catalog documents, entries, channels, platforms, and update manifests.

## Install

```powershell
dotnet add package Novolis.Registry.Primitives
```

Requires .NET 11.

## Quick start

```csharp
using Novolis.Registry.Primitives.Updates;

var comparison = UpdateVersionComparer.Compare("2027.0.0.4", "2027.0.0.9");
```

`comparison` is negative when the first version is older. Manifest and catalog types in this package stay free of GitHub, Avalonia, and MAUI.
