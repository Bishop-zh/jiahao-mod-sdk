using System;
using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>读取已加载 Mod 的包信息，预检版本和依赖。</summary>
public static class WorkshopPackages
{
    /// <summary>读取当前 Mod 或指定 Mod 的公开信息。</summary>
    /// <param name="requestId">本批内唯一，用于关联回调。</param>
    /// <param name="modId">目标 Mod 的稳定 ID。省略时使用当前 Mod。</param>
    /// <returns>请求命令。成功回调含包元数据、启用状态和可用状态。</returns>
    public static WorkshopCommand Inspect(string requestId, string? modId = null) =>
        modId is null
            ? WorkshopHost.Request(requestId, "mod.inspect")
            : WorkshopHost.Request(requestId, "mod.inspect", new { id = modId });

    /// <summary>用当前已选包预检一个候选 Mod 的版本和依赖。</summary>
    /// <param name="requestId">本批内唯一，用于关联回调。</param>
    /// <param name="modId">要预检的 Mod ID。</param>
    /// <param name="version">候选包版本，格式为 major.minor.patch，默认 1.0.0。</param>
    /// <param name="apiVersion">候选要求的最低宿主 API 版本，默认 1.0.0。</param>
    /// <param name="dependencies">候选包依赖，省略时按无依赖处理。</param>
    /// <returns>请求命令。成功回调含候选 <c>status</c>、<c>ordered_ids</c> 和 <c>diagnostics</c>。</returns>
    public static WorkshopCommand Preview(
        string requestId, string modId, string version = "1.0.0", string apiVersion = "1.0.0",
        IReadOnlyList<WorkshopDependency>? dependencies = null) =>
        WorkshopHost.Request(requestId, "mod.preview",
            new { id = modId, version, apiVersion, dependencies = dependencies ?? Array.Empty<WorkshopDependency>() });
}
