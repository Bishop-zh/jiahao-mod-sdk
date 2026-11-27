using System;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>Requests game services; the host delivers results on a later frame.</summary>
public static class WorkshopHost
{
    public const string Capability = "host";
    public const string ResultEvent = "host_result";
    public const string LoadedEvent = "mod_loaded";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    /// <summary>Send a request with no arguments. Use a unique ID within the event batch.</summary>
    public static WorkshopCommand Request(string requestId, string operation) =>
        Request(requestId, operation, new { });

    /// <summary>Use a JSON object or a record with fields matching the documented operation.</summary>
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
