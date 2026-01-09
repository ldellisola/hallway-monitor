using System.Text.Json;
using System.Text.Json.Serialization;

namespace HallwayMonitor.Entur;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(GraphQlRequest))]
[JsonSerializable(typeof(string[]))]
internal partial class GraphQlJsonContext : JsonSerializerContext;