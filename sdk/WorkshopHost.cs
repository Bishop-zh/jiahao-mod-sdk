using System;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>请求游戏服务。宿主会在后续帧返回结果。</summary>
public static class WorkshopHost
{
    public const string Capability = "host";
    public const string ResultEvent = "host_result";
    public const string LoadedEvent = "mod_loaded";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    /// <summary>发送无参数的请求。请求 ID 在同一批事件内须唯一。</summary>
    public static WorkshopCommand Request(string requestId, string operation) =>
        Request(requestId, operation, new { });

    /// <summary>使用 JSON 对象或记录类型，字段须符合该操作的文档。</summary>
    public static WorkshopCommand Request<T>(string requestId, string operation, T arguments) =>
        new("host_request", requestId, JsonSerializer.Serialize(new { operation, arguments }, JsonOptions));

    public static bool TryReadResult(WorkshopEvent @event, out WorkshopHostResult result)
    {
        result = default;
        if (@event.Name != ResultEvent
            || !@event.Fields.TryGetValue("request_id", out var requestId)
            || !@event.Fields.TryGetValue("operation", out var operation)
            || !@event.Fields.TryGetValue("ok", out var ok) || ok is not ("true" or "false")
            || !@event.Fields.TryGetValue("error", out var error)
            || !@event.Fields.TryGetValue("data", out var json)) return false;
        try
        {
            using var parsed = JsonDocument.Parse(json);
            if (parsed.RootElement.ValueKind != JsonValueKind.Object) return false;
            result = new(requestId, operation, ok == "true", error, parsed.RootElement.Clone());
            return true;
        }
        catch (JsonException) { return false; }
    }
}

public readonly record struct WorkshopHostResult(string RequestId, string Operation, bool Ok, string Error, JsonElement Data);
