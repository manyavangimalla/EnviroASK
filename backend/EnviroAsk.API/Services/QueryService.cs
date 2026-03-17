using System.Text;
using System.Text.Json;
using EnviroAsk.API.Models.DTOs;
using Microsoft.Extensions.Logging;

namespace EnviroAsk.API.Services;

public class QueryService : IQueryService
{
    private readonly IHttpClientFactory _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<QueryService> _log;

    public QueryService(IHttpClientFactory httpClient, IConfiguration config, ILogger<QueryService> log)
    {
        _httpClient = httpClient;
        _config = config;
        _log = log;
    }

    public async Task<QueryResponse?> AskAsync(Guid documentId, string question, CancellationToken ct = default)
    {
        var baseUrl = _config["AiService:BaseUrl"] ?? "http://localhost:8000";
        var client = _httpClient.CreateClient();
        var body = JsonSerializer.Serialize(new { document_id = documentId.ToString(), question });
        var content = new StringContent(body, Encoding.UTF8, "application/json");
        try
        {
            var response = await client.PostAsync($"{baseUrl}/query", content, ct);
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync(ct);
            var parsed = JsonSerializer.Deserialize<JsonElement>(json);
            var answer = parsed.GetProperty("answer").GetString() ?? "";
            var citations = new List<SourceCitation>();
            if (parsed.TryGetProperty("citations", out var c) && c.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in c.EnumerateArray())
                {
                    var text = item.GetProperty("text").GetString() ?? "";
                    var chunkIndex = item.TryGetProperty("chunk_index", out var ci) ? ci.GetInt32() : 0;
                    var score = item.TryGetProperty("score", out var s) ? s.GetDouble() : 0;
                    citations.Add(new SourceCitation(text, chunkIndex, score));
                }
            }
            return new QueryResponse(answer, citations);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Query failed for document {DocumentId}", documentId);
            return null;
        }
    }
}
