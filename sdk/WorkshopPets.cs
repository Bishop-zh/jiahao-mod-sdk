using System;
using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>注册、启用和播放当前 Mod 提供的动画桌宠。</summary>
/// <remarks>声明 host、pet 和 images 能力，并通过 WorkshopAsset 声明所有帧图片。每个 Mod 最多四个角色、每个角色最多八个动作。</remarks>
public static class WorkshopPets
{
    /// <summary>注册或更新一个动画桌宠及其待机和动作动画。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 命名空间中的桌宠 ID。</param>
    /// <param name="name">展示名称，非空且最多 96 个字符。</param>
    /// <param name="idle">循环待机动画，包含图片资源 ID 和逐帧毫秒时长。</param>
    /// <param name="actions">最多八个动作，动作 ID 在该桌宠内唯一。省略时注册空动作集合。</param>
    /// <returns>请求命令。host_result 成功数据包含 id、name、idle_frame_count 和动作 ID 数组 actions。</returns>
    public static WorkshopCommand Register(string requestId, string id, string name, WorkshopPetAnimation idle, IReadOnlyList<WorkshopPetAction>? actions = null) =>
        WorkshopHost.Request(requestId, "pet.register", new { id, name, idle, actions = actions ?? Array.Empty<WorkshopPetAction>() });

    /// <summary>读取当前 Mod 注册的全部桌宠摘要。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <returns>请求命令。成功数据包含按 ID 排序的 pets 数组。</returns>
    public static WorkshopCommand List(string requestId) => WorkshopHost.Request(requestId, "pet.list");

    /// <summary>切换到当前 Mod 的一个已注册桌宠并播放其待机动画。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 已注册的桌宠 ID。</param>
    /// <returns>请求命令。成功数据包含 id、name、idle_frame_count 和动作 ID 数组 actions。</returns>
    public static WorkshopCommand Activate(string requestId, string id) =>
        WorkshopHost.Request(requestId, "pet.activate", new { id });

    /// <summary>让当前已启用的 Mod 桌宠播放一个已注册动作。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前已启用且属于本 Mod 的桌宠 ID。</param>
    /// <param name="actionId">该桌宠的已注册动作 ID。</param>
    /// <returns>请求命令。成功数据包含 id 和 action_id，未启用时返回 pet_not_active。</returns>
    public static WorkshopCommand Play(string requestId, string id, string actionId) =>
        WorkshopHost.Request(requestId, "pet.play", new { id, action_id = actionId });

    /// <summary>撤销当前 Mod 的角色接管，恢复宿主原本选中的角色。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <returns>请求命令。成功数据包含 restored=true。</returns>
    public static WorkshopCommand Restore(string requestId) => WorkshopHost.Request(requestId, "pet.restore");

    /// <summary>移除一个已注册桌宠，并在它处于启用状态时恢复原角色。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 已注册的桌宠 ID。</param>
    /// <returns>请求命令。成功数据包含移除的 id。</returns>
    public static WorkshopCommand Unregister(string requestId, string id) =>
        WorkshopHost.Request(requestId, "pet.unregister", new { id });
}

/// <summary>一段循环待机动画。一个 Mod 的全部桌宠共用 16 Mi 解码像素预算。</summary>
/// <param name="Frames">一至十六个内嵌图片资源 ID；同一段动画中各帧尺寸必须相同。</param>
/// <param name="DurationsMs">与 Frames 等长的毫秒时长，每帧 16–10000 毫秒，整段最多 120000 毫秒。</param>
public sealed record WorkshopPetAnimation(IReadOnlyList<string> Frames, IReadOnlyList<int> DurationsMs);

/// <summary>一段具名桌宠动作动画。</summary>
/// <param name="Id">桌宠内唯一的动作 ID。</param>
/// <param name="Frames">一至十六个内嵌图片资源 ID；同一段动画中各帧尺寸必须相同。</param>
/// <param name="DurationsMs">与 Frames 等长的毫秒时长，每帧 16–10000 毫秒，整段最多 120000 毫秒。</param>
public sealed record WorkshopPetAction(string Id, IReadOnlyList<string> Frames, IReadOnlyList<int> DurationsMs);
