using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;

namespace HallwayMonitor.Entur;

internal sealed class GraphQlClient(HttpClient httpClient) : IDisposable
{
    public async Task<HttpResponseMessage> SendGraphQlQuery(
        string path,
        [StringSyntax("GraphQL")] string query,
        Dictionary<string, object>? variables = null,
        CancellationToken ct = default
    )
    {
        var content = new StringContent(
            JsonSerializer.Serialize(new GraphQlRequest(query, variables), GraphQlJsonContext.Default.GraphQlRequest),
            Encoding.UTF8,
            "application/json"
        );

        return await httpClient.PostAsync(path, content, ct);
    }
    public void Dispose()
    {
        httpClient.Dispose();
    }
}