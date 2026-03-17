using EnviroAsk.API.Models.DTOs;

namespace EnviroAsk.API.Services;

public interface IQueryService
{
    Task<QueryResponse?> AskAsync(Guid documentId, string question, CancellationToken ct = default);
}
