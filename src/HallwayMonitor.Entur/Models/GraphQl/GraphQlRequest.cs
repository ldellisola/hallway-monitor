using System.Text.Json.Serialization;

namespace HallwayMonitor.Entur;

internal record GraphQlRequest(
    string Query,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    Dictionary<string, object>? Variables = null
);