using EnviroAsk.API.Models.DTOs;
using EnviroAsk.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EnviroAsk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QueryController : ControllerBase
{
    private readonly IQueryService _query;
    private readonly IDocumentService _docs;

    public QueryController(IQueryService query, IDocumentService docs)
    {
        _query = query;
        _docs = docs;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? Guid.Empty.ToString());

    [HttpPost]
    [ProducesResponseType(typeof(QueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Post([FromBody] QueryRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest();

        if (!await _docs.UserOwnsDocumentAsync(UserId, request.DocumentId, ct))
            return NotFound();

        var response = await _query.AskAsync(request.DocumentId, request.Question, ct);
        return response == null ? NotFound() : Ok(response);
    }
}
