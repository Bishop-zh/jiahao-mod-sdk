using System;
using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>受信任的本地工坊插件。命令以请求的形式交给宿主校验。</summary>
/// <remarks>插件拥有游戏进程的权限。</remarks>
public interface IWorkshopMod
{
    WorkshopModDefinition Describe();
    IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event);
}

public sealed record WorkshopModDefinition(
    string Id, string Title, string Description, bool IsGameMode,
    IReadOnlyList<string> Events, IReadOnlyList<string> Capabilities)
{
    /// <summary>包版本，由三段数字组成。</summary>
    public string Version { get; init; } = "1.0.0";
    /// <summary>要求的最低宿主 SDK API 版本，主版本号须与宿主一致。</summary>
    public string ApiVersion { get; init; } = "1.0.0";
    public IReadOnlyList<WorkshopDependency> Dependencies { get; init; } = Array.Empty<WorkshopDependency>();

    /// <summary>内嵌在同一个已获批准的 DLL 中的图片和音频，以准确的资源名称引用。</summary>
    public IReadOnlyList<WorkshopAsset> Assets { get; init; } = Array.Empty<WorkshopAsset>();
}

public sealed record WorkshopAsset(string Id, string ResourceName);

/// <summary>版本范围包含 MinimumVersion，排除 MaximumVersion。空边界代表无限制。</summary>
public sealed record WorkshopDependency(string Id, string MinimumVersion = "", string MaximumVersion = "", bool Optional = false);

public sealed record WorkshopEvent(
    string Name, IReadOnlyDictionary<string, string> Fields,
    IReadOnlyDictionary<string, string> Saved);

public readonly record struct WorkshopCommand(string Kind, string Id = "", string Value = "");
