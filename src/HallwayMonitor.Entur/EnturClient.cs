using System.Net.Http.Json;
using HallwayMonitor.Entur.Models;
using HallwayMonitor.Entur.Models.Internal;


namespace HallwayMonitor.Entur;

public sealed class EnturClient(IHttpClientFactory httpClientFactory) : IDisposable
{
    private readonly GraphQlClient _http = new(httpClientFactory.CreateClient("entur"));

    public async Task<string[]> GetStopId(string name, string type)
    {
        using var response = await _http.SendGraphQlQuery("stop-places/v1/graphql",
            """
            query getStop($name: String!, $type: StopPlaceType) {
              query: stopPlace(query: $name, stopPlaceType: [$type] ){
                id
                name {
                  value
                }
              } 
            }

            """,
            new() { ["name"] = name, ["type"] = type }
        );
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync(EnturJsonContext.Default.GraphQlResponseEnturStopPlaceArray);

        return [..data!.Data.Query.Select(t => t.Id)];
    }

    public async Task<PublicTransportLine[]> GetPublicTransportLinesWithDeparture(string[] stopIds)
    {
        using var response = await _http.SendGraphQlQuery("journey-planner/v3/graphql",
            """
            query getEstimatedCalls($stopIds: [String] ) {
              query: stopPlaces(ids: $stopIds) {
                estimatedCalls(timeRange: 1200,includeCancelledTrips: false, numberOfDepartures: 10) {     
                  expectedDepartureTime
                  destinationDisplay {
                    frontText
                  }
                  serviceJourney {
                    journeyPattern {
                      line {
                        publicCode
                      }
                    }
                  }
                }
              }
            }
            """,
            new() { ["stopIds"] = stopIds }
        );
        
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync(EnturJsonContext.Default.GraphQlResponseEnturStopEstimatedCallsArray);

        return
        [
            ..data!
                .Data
                .Query
                .SelectMany(r => r
                    .EstimatedCalls
                    .GroupBy(t => (t.ServiceJourney.JourneyPattern.Line.PublicCode, t.DestinationDisplay.FrontText))
                    .Select(t =>
                        new PublicTransportLine(t.Key.PublicCode, t.Key.FrontText,
                            [..t.Select(r => r.ExpectedDepartureTime)]))
                )
        ];
    }

    
    public async Task<PublicTransportLine[]> GetPublicTransportLinesWithDeparture(string stopId, string transportMode)
    {
        using var response = await _http.SendGraphQlQuery("journey-planner/v3/graphql",
            """
            query getEstimagedCalls($stopId: String!, $transportMode: TransportMode) {
              query: stopPlace(id: $stopId) {
                estimatedCalls(timeRange: 1200,includeCancelledTrips: false, numberOfDepartures: 10, whiteListedModes:[$transportMode]) {     
                  expectedDepartureTime
                  destinationDisplay {
                    frontText
                  }
                  serviceJourney {
                    journeyPattern {
                      line {
                        publicCode
                      }
                    }
                  }
                }
              }
            }
            """,
            new() { ["stopId"] = stopId, ["$transportMode"] = transportMode }
        );
        
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync(EnturJsonContext.Default.GraphQlResponseEnturStopEstimatedCallsArray);

        return
        [
            ..data!
                .Data
                .Query
                .SelectMany(r => r
                    .EstimatedCalls
                    .GroupBy(t => (t.ServiceJourney.JourneyPattern.Line.PublicCode, t.DestinationDisplay.FrontText))
                    .Select(t =>
                        new PublicTransportLine(t.Key.PublicCode, t.Key.FrontText,
                            [..t.Select(s => s.ExpectedDepartureTime)]))
                )
        ];
    }

    


    public void Dispose()
    {
        _http.Dispose();
    }
}