namespace HallwayMonitor.Entur;

internal sealed record GraphQlResponse<T>(GraphQlResponseData<T> Data);