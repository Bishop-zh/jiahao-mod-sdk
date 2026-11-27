using System.Collections.Generic;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>Optional method patches on the same approved IWorkshopMod instance.</summary>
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

/// <summary>Names identify documented host methods with a version suffix.</summary>
public sealed record WorkshopMethodPatch(string Method, WorkshopMethodStage Stage);

/// <summary>Before can replace Arguments. Replace and After can replace Result.</summary>
public sealed record WorkshopMethodContext(
    string Method, WorkshopMethodStage Stage, JsonElement Arguments, JsonElement Result);

/// <summary>Every applied value is a complete JSON object checked by the target method.</summary>
public readonly record struct WorkshopMethodOutcome(bool Applied, JsonElement Value)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    public static WorkshopMethodOutcome Pass => default;

    public static WorkshopMethodOutcome Set<T>(T value) => new(true, JsonSerializer.SerializeToElement(value, JsonOptions));
}
