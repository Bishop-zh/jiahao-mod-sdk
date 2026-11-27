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
