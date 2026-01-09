using System.Text.Json;
using System.Text.Json.Serialization;

namespace HallwayMonitor.Entur.Models.Internal;


internal sealed record EnturDestinationDisplay(string FrontText);
internal sealed record EnturEstimatedCall(DateTimeOffset ExpectedDepartureTime, EnturDestinationDisplay DestinationDisplay, EnturServiceJourney ServiceJourney);
internal sealed record EnturGlobalizedString(string Value);
internal sealed record EnturJourneyPattern(EnturLine Line);
internal sealed record EnturLine(string PublicCode);
internal sealed record EnturServiceJourney(EnturJourneyPattern JourneyPattern);
internal sealed record EnturStopEstimatedCalls(EnturEstimatedCall[] EstimatedCalls);
internal sealed record EnturStopPlace(string Id,EnturGlobalizedString Name);


[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(GraphQlRequest))]
[JsonSerializable(typeof(GraphQlResponse<EnturStopEstimatedCalls[]>))]
[JsonSerializable(typeof(GraphQlResponse<EnturStopPlace[]>))]
[JsonSerializable(typeof(string[]))]
internal partial class EnturJsonContext : JsonSerializerContext;