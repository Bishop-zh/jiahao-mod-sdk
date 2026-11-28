using System;
using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>受信任的本地工坊插件。命令以请求的形式交给宿主校验。</summary>
/// <remarks>插件拥有游戏进程的权限。</remarks>
public interface IWorkshopMod
{
    /// <summary>声明插件 ID、显示信息、事件、能力和最低 SDK 版本。</summary>
    /// <returns>宿主加载插件前校验的定义。</returns>
    WorkshopModDefinition Describe();
    /// <summary>处理一个宿主事件，并提交本批待执行的命令。</summary>
    /// <param name="event">事件名、宿主字段及当前 Mod 的保存快照。</param>
    /// <returns>按顺序执行的命令。无动作时返回空列表。</returns>
    IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event);
}

/// <summary>宿主发现插件时读取的清单。</summary>
/// <param name="Id">Mod 的稳定小写 ID。</param>
/// <param name="Title">玩家看见的名称。</param>
/// <param name="Description">玩家看见的简介。</param>
/// <param name="IsGameMode">是否提供可启动的玩法入口。</param>
/// <param name="Events">插件会处理的事件名称。</param>
/// <param name="Capabilities">插件请求的能力名称。</param>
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

/// <summary>在当前 Mod DLL 中注册嵌入资源。</summary>
/// <param name="Id">C# 命令中引用的简短资源 ID。</param>
/// <param name="ResourceName">编译时分配的完整嵌入资源名称。</param>
public sealed record WorkshopAsset(string Id, string ResourceName);

/// <summary>依赖另一个 Mod，并指定允许的包版本范围。</summary>
/// <param name="Id">被依赖的 Mod ID。</param>
/// <param name="MinimumVersion">包含此版本。空字符串表示无下界。</param>
/// <param name="MaximumVersion">排除此版本。空字符串表示无上界。</param>
/// <param name="Optional">允许依赖缺失。依赖存在时仍需满足版本范围。</param>
public sealed record WorkshopDependency(string Id, string MinimumVersion = "", string MaximumVersion = "", bool Optional = false);

/// <summary>宿主送给当前 Mod 的事件。</summary>
/// <param name="Name">事件名称，须由插件在 Describe 中声明。</param>
/// <param name="Fields">该事件携带的只读字段，传输值为字符串。</param>
/// <param name="Saved">属于当前 Mod 的只读保存状态快照。</param>
public sealed record WorkshopEvent(
    string Name, IReadOnlyDictionary<string, string> Fields,
    IReadOnlyDictionary<string, string> Saved);

/// <summary>从 OnEvent 返回，由嘉豪执行的命令。</summary>
/// <param name="Kind">命令类型。</param>
/// <param name="Id">命令 ID，语义由类型决定。</param>
/// <param name="Value">命令的文本值，语义由类型决定。</param>
public readonly record struct WorkshopCommand(string Kind, string Id = "", string Value = "");
