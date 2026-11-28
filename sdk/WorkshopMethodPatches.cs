using System.Collections.Generic;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>在同一个已获批准的 IWorkshopMod 实例上提供可选的方法补丁。</summary>
public interface IWorkshopMethodPatches
{
    IReadOnlyList<WorkshopMethodPatch> DescribeMethodPatches();
    WorkshopMethodOutcome PatchMethod(WorkshopMethodContext context);
}

public enum WorkshopMethodStage
{
    Before,
    Replace,
    After
}

/// <summary>名称对应文档中带版本后缀的宿主方法。</summary>
public sealed record WorkshopMethodPatch(string Method, WorkshopMethodStage Stage);

/// <summary>Before 可替换 Arguments，Replace 和 After 可替换 Result。</summary>
public sealed record WorkshopMethodContext(
    string Method, WorkshopMethodStage Stage, JsonElement Arguments, JsonElement Result);

/// <summary>每个应用的值都是完整的 JSON 对象，由目标方法校验。</summary>
public readonly record struct WorkshopMethodOutcome(bool Applied, JsonElement Value)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    public static WorkshopMethodOutcome Pass => default;

    public static WorkshopMethodOutcome Set<T>(T value) => new(true, JsonSerializer.SerializeToElement(value, JsonOptions));
}

/// <summary>查询支持的方法补丁和本 Mod 的补丁错误。</summary>
public static class WorkshopMethodPatches
{
    /// <summary>列出允许打补丁的宿主方法及补丁阶段。</summary>
    /// <param name="requestId">本批内唯一，用于关联回调。</param>
    /// <returns>请求命令。成功回调含 <c>methods</c> 和 <c>stages</c>。</returns>
    public static WorkshopCommand ListMethods(string requestId) =>
        WorkshopHost.Request(requestId, "patches.catalog");

    /// <summary>读取当前 Mod 的补丁失败记录。</summary>
    /// <param name="requestId">本批内唯一，用于关联回调。</param>
    /// <returns>请求命令。成功回调的 <c>failures</c> 中每条记录含补丁 ID、方法、阶段及错误。</returns>
    public static WorkshopCommand GetStatus(string requestId) =>
        WorkshopHost.Request(requestId, "patches.status");
}

/// <summary>二十一点庄家要牌判断的固定补丁入口。</summary>
public static class WorkshopDealerDecisionPatch
{
    private const string Method = "blackjack.dealer_should_hit.v1";

    /// <summary>声明参与庄家要牌判断。</summary>
    /// <param name="stage">Before 修改参数，Replace 替换结果，After 修改已有结果。</param>
    /// <returns>添加到 DescribeMethodPatches 返回列表的声明。</returns>
    public static WorkshopMethodPatch Declare(WorkshopMethodStage stage) => new(Method, stage);

    /// <summary>识别庄家要牌回调并读取其参数，适用于三个阶段。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="arguments">读取成功时填充的庄家判断参数。</param>
    /// <returns>目标匹配且参数有效时为 true。</returns>
    public static bool TryReadArguments(WorkshopMethodContext context, out WorkshopDealerDecisionArguments arguments)
    {
        arguments = default;
        if (context.Method != Method
            || !WorkshopPatchReading.Integer(context.Arguments, "total", 0, 40, out var total)
            || !WorkshopPatchReading.Boolean(context.Arguments, "soft", out var soft)
            || !WorkshopPatchReading.Integer(context.Arguments, "stand_total", 12, 20, out var standTotal)
            || !WorkshopPatchReading.Boolean(context.Arguments, "dealer_hits_soft_17", out var hitsSoft17)) return false;
        arguments = new(total, soft, standTotal, hitsSoft17);
        return true;
    }

    /// <summary>读取当前庄家要牌结果。Before 尚无结果，Replace 在前序补丁未提供结果时也没有结果。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="value">读取成功时为当前的要牌决定。</param>
    /// <returns>匹配目标、阶段允许且存在有效结果时为 true。</returns>
    public static bool TryReadResult(WorkshopMethodContext context, out bool value)
    {
        value = default;
        return context.Method == Method && context.Stage != WorkshopMethodStage.Before
            && WorkshopPatchReading.Boolean(context.Result, "value", out value);
    }

    /// <summary>在 Before 阶段替换庄家判断的完整参数。</summary>
    /// <param name="total">当前总点数，范围 0–40。</param>
    /// <param name="soft">当前是否为软牌。</param>
    /// <param name="standTotal">停牌点数，范围 12–20。</param>
    /// <param name="dealerHitsSoft17">庄家是否在软 17 要牌。</param>
    /// <returns>从 Before 回调返回的参数替换结果。</returns>
    public static WorkshopMethodOutcome SetArguments(int total, bool soft, int standTotal, bool dealerHitsSoft17) =>
        WorkshopMethodOutcome.Set(new { total, soft, stand_total = standTotal, dealer_hits_soft_17 = dealerHitsSoft17 });

    /// <summary>在 Replace 或 After 阶段设置庄家的要牌决定。</summary>
    /// <param name="value">true 表示继续要牌，false 表示停牌。</param>
    /// <returns>从 Replace 或 After 回调返回的结果替换值。</returns>
    public static WorkshopMethodOutcome SetResult(bool value) => WorkshopMethodOutcome.Set(new { value });
}

/// <summary>庄家要牌判断的参数。</summary>
/// <param name="Total">总点数，范围 0–40。</param>
/// <param name="Soft">是否为软牌。</param>
/// <param name="StandTotal">停牌点数，范围 12–20。</param>
/// <param name="DealerHitsSoft17">是否在软 17 要牌。</param>
public readonly record struct WorkshopDealerDecisionArguments(int Total, bool Soft, int StandTotal, bool DealerHitsSoft17);

/// <summary>二十一点手牌派彩的固定补丁入口。</summary>
public static class WorkshopHandPayoutPatch
{
    private const string Method = "blackjack.hand_payout.v1";

    /// <summary>声明参与手牌派彩计算。</summary>
    /// <param name="stage">Before 修改参数，Replace 替换结果，After 修改已有结果。</param>
    /// <returns>添加到 DescribeMethodPatches 返回列表的声明。</returns>
    public static WorkshopMethodPatch Declare(WorkshopMethodStage stage) => new(Method, stage);

    /// <summary>识别手牌派彩回调并读取参数，适用于三个阶段。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="arguments">读取成功时填充的派彩参数。</param>
    /// <returns>目标匹配且参数有效时为 true。</returns>
    public static bool TryReadArguments(WorkshopMethodContext context, out WorkshopHandPayoutArguments arguments)
    {
        arguments = default;
        if (context.Method != Method
            || !WorkshopPatchReading.Text(context.Arguments, "outcome", out var token)
            || token is not ("blackjack" or "win" or "push" or "lose" or "loss")
            || !System.Enum.TryParse<WorkshopPayoutOutcome>(token, true, out var outcome)
            || !System.Enum.IsDefined(outcome)
            || !WorkshopPatchReading.Integer(context.Arguments, "wager", 0, 1_000_000_000, out var wager)
            || !WorkshopPatchReading.Integer(context.Arguments, "natural_numerator", 1, 10, out var numerator)
            || !WorkshopPatchReading.Integer(context.Arguments, "natural_denominator", 1, 10, out var denominator)) return false;
        arguments = new(outcome, wager, numerator, denominator);
        return true;
    }

    /// <summary>读取当前派彩金额。Before 尚无结果，Replace 在前序补丁未提供结果时也没有结果。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="value">读取成功时为当前派彩金额，范围 0–2147483647。</param>
    /// <returns>匹配目标、阶段允许且存在有效结果时为 true。</returns>
    public static bool TryReadResult(WorkshopMethodContext context, out int value)
    {
        value = default;
        return context.Method == Method && context.Stage != WorkshopMethodStage.Before
            && WorkshopPatchReading.Integer(context.Result, "value", 0, int.MaxValue, out value);
    }

    /// <summary>在 Before 阶段替换派彩计算的完整参数。</summary>
    /// <param name="outcome">当前手牌的输赢类型。</param>
    /// <param name="wager">下注金额，范围 0–1000000000，单位沿用当前练习桌。</param>
    /// <param name="naturalNumerator">天然二十一点派彩分子，范围 1–10。</param>
    /// <param name="naturalDenominator">天然二十一点派彩分母，范围 1–10。</param>
    /// <returns>从 Before 回调返回的参数替换结果。</returns>
    public static WorkshopMethodOutcome SetArguments(WorkshopPayoutOutcome outcome, int wager, int naturalNumerator, int naturalDenominator) =>
        WorkshopMethodOutcome.Set(new { outcome = OutcomeToken(outcome), wager, naturalNumerator, naturalDenominator });

    /// <summary>在 Replace 或 After 阶段设置派彩金额。</summary>
    /// <param name="value">派彩金额，范围 0–2147483647，单位沿用当前练习桌。</param>
    /// <returns>从 Replace 或 After 回调返回的结果替换值。</returns>
    public static WorkshopMethodOutcome SetResult(int value) => WorkshopMethodOutcome.Set(new { value });

    private static string OutcomeToken(WorkshopPayoutOutcome outcome) => outcome switch
    {
        WorkshopPayoutOutcome.Blackjack => "blackjack",
        WorkshopPayoutOutcome.Win => "win",
        WorkshopPayoutOutcome.Push => "push",
        WorkshopPayoutOutcome.Lose => "lose",
        WorkshopPayoutOutcome.Loss => "loss",
        _ => throw new System.ArgumentOutOfRangeException(nameof(outcome))
    };
}

/// <summary>手牌派彩计算的参数。</summary>
/// <param name="Outcome">手牌输赢类型。</param>
/// <param name="Wager">下注金额，范围 0–1000000000。</param>
/// <param name="NaturalNumerator">天然二十一点派彩分子，范围 1–10。</param>
/// <param name="NaturalDenominator">天然二十一点派彩分母，范围 1–10。</param>
public readonly record struct WorkshopHandPayoutArguments(WorkshopPayoutOutcome Outcome, int Wager, int NaturalNumerator, int NaturalDenominator);

/// <summary>手牌派彩的输赢类型。</summary>
public enum WorkshopPayoutOutcome
{
    /// <summary>天然二十一点。</summary>
    Blackjack,
    /// <summary>胜利。</summary>
    Win,
    /// <summary>平局。</summary>
    Push,
    /// <summary>失败，宿主支持的 lose 值。</summary>
    Lose,
    /// <summary>失败，宿主支持的 loss 值。</summary>
    Loss
}

/// <summary>作者气泡文字的固定补丁入口。</summary>
public static class WorkshopBubbleTextPatch
{
    private const string Method = "workshop.bubble_text.v1";

    /// <summary>声明参与作者气泡文字处理。</summary>
    /// <param name="stage">Before 修改传入文字，Replace 替换结果，After 修改已有文字。</param>
    /// <returns>添加到 DescribeMethodPatches 返回列表的声明。</returns>
    public static WorkshopMethodPatch Declare(WorkshopMethodStage stage) => new(Method, stage);

    /// <summary>识别作者气泡回调并读取传入文字，适用于三个阶段。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="text">读取成功时为传入文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>目标匹配且参数有效时为 true。</returns>
    public static bool TryReadArguments(WorkshopMethodContext context, out string text)
    {
        text = "";
        return context.Method == Method && WorkshopPatchReading.Text(context.Arguments, "text", out text);
    }

    /// <summary>读取当前气泡文字结果。Before 尚无结果，Replace 在前序补丁未提供结果时也没有结果。</summary>
    /// <param name="context">宿主传给 PatchMethod 的上下文。</param>
    /// <param name="text">读取成功时为当前气泡文字。</param>
    /// <returns>匹配目标、阶段允许且存在有效结果时为 true。</returns>
    public static bool TryReadResult(WorkshopMethodContext context, out string text)
    {
        text = "";
        return context.Method == Method && context.Stage != WorkshopMethodStage.Before
            && WorkshopPatchReading.Text(context.Result, "text", out text);
    }

    /// <summary>在 Before 阶段替换传入的气泡文字。</summary>
    /// <param name="text">替换文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>从 Before 回调返回的参数替换结果。</returns>
    public static WorkshopMethodOutcome SetArguments(string text) => WorkshopMethodOutcome.Set(new { text });

    /// <summary>在 Replace 或 After 阶段设置最终气泡文字。</summary>
    /// <param name="text">最终文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>从 Replace 或 After 回调返回的结果替换值。</returns>
    public static WorkshopMethodOutcome SetResult(string text) => WorkshopMethodOutcome.Set(new { text });
}

internal static class WorkshopPatchReading
{
    internal static bool Integer(JsonElement obj, string key, int minimum, int maximum, out int value)
    {
        value = default;
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(key, out var field)
            || field.ValueKind != JsonValueKind.Number || !field.TryGetDouble(out var number)
            || !double.IsFinite(number) || number < minimum || number > maximum || System.Math.Truncate(number) != number) return false;
        value = (int)number;
        return true;
    }

    internal static bool Boolean(JsonElement obj, string key, out bool value)
    {
        value = default;
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(key, out var field)
            || field.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
        value = field.GetBoolean();
        return true;
    }

    internal static bool Text(JsonElement obj, string key, out string value)
    {
        value = "";
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(key, out var field)
            || field.ValueKind != JsonValueKind.String) return false;
        value = field.GetString()!;
        return System.Text.Encoding.UTF8.GetByteCount(value) <= 8192;
    }
}
