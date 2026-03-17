using EnviroAsk.API.Models.DTOs;

namespace EnviroAsk.API.Services;

public interface IDocumentService
{
    Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(Guid userId, CancellationToken ct = default);
    Task<DocumentDto?> UploadAsync(Guid userId, IFormFile file, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid documentId, CancellationToken ct = default);
    Task<bool> UserOwnsDocumentAsync(Guid userId, Guid documentId, CancellationToken ct = default);
}
