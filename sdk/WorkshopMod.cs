using System;
using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>Trusted local Workshop plugin. Commands are requests validated by the host.</summary>
/// <remarks>Executes with the game's process privileges; this interface is not a sandbox.</remarks>
public interface IWorkshopMod
{
    WorkshopModDefinition Describe();
    IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event);
}

public sealed record WorkshopModDefinition(
    string Id, string Title, string Description, bool IsGameMode,
    IReadOnlyList<string> Events, IReadOnlyList<string> Capabilities)
{
    /// <summary>Package version, written as three numeric components.</summary>
    public string Version { get; init; } = "1.0.0";
    /// <summary>Minimum host SDK API version. The host must share its major version.</summary>
    public string ApiVersion { get; init; } = "1.0.0";
    public IReadOnlyList<WorkshopDependency> Dependencies { get; init; } = Array.Empty<WorkshopDependency>();

    /// <summary>Image and audio resources embedded in the same approved DLL, addressed by exact resource name.</summary>
    public IReadOnlyList<WorkshopAsset> Assets { get; init; } = Array.Empty<WorkshopAsset>();
}

public sealed record WorkshopAsset(string Id, string ResourceName);

/// <summary>Versions include MinimumVersion and exclude MaximumVersion. Empty bounds are unrestricted.</summary>
public sealed record WorkshopDependency(string Id, string MinimumVersion = "", string MaximumVersion = "", bool Optional = false);

public sealed record WorkshopEvent(
    string Name, IReadOnlyDictionary<string, string> Fields,
    IReadOnlyDictionary<string, string> Saved);

public readonly record struct WorkshopCommand(string Kind, string Id = "", string Value = "");
