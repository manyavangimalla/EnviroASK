using EnviroAsk.API.Data;
using EnviroAsk.API.Models;
using EnviroAsk.API.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EnviroAsk.API.Services;

public class DocumentService : IDocumentService
{
    private readonly EnviroAskDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IHttpClientFactory _httpClient;
    private readonly IConfiguration _config;
    private const long MaxFileBytes = 25 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = ["pdf"];

    public DocumentService(EnviroAskDbContext db, IWebHostEnvironment env, IHttpClientFactory httpClient, IConfiguration config)
    {
        _db = db;
        _env = env;
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(Guid userId, CancellationToken ct = default)
    {
        var docs = await _db.Documents
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync(ct);
        return docs.Select(d => new DocumentDto(d.Id, d.FileName, d.FileSizeBytes, d.UploadedAt, d.IsIndexed));
    }

    public async Task<DocumentDto?> UploadAsync(Guid userId, IFormFile file, CancellationToken ct = default)
    {
        if (file.Length == 0 || file.Length > MaxFileBytes)
            return null;

        var ext = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return null;

        var dir = Path.Combine(_env.ContentRootPath, "uploads", userId.ToString());
        Directory.CreateDirectory(dir);
        var id = Guid.NewGuid();
        var fileName = $"{id}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(dir, fileName);

        await using (var stream = File.Create(path))
            await file.CopyToAsync(stream, ct);

        var doc = new Document
        {
            Id = id,
            UserId = userId,
            FileName = file.FileName,
            StoragePath = path,
            FileSizeBytes = file.Length,
            UploadedAt = DateTime.UtcNow,
            IsIndexed = false
        };
        _db.Documents.Add(doc);
        await _db.SaveChangesAsync(ct);

        await IndexDocumentAsync(doc, ct);

        return new DocumentDto(doc.Id, doc.FileName, doc.FileSizeBytes, doc.UploadedAt, doc.IsIndexed);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid documentId, CancellationToken ct = default)
    {
        var doc = await _db.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId, ct);
        if (doc == null) return false;
        try { File.Delete(doc.StoragePath); } catch { }
        _db.Documents.Remove(doc);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> UserOwnsDocumentAsync(Guid userId, Guid documentId, CancellationToken ct = default)
        => await _db.Documents.AnyAsync(d => d.Id == documentId && d.UserId == userId, ct);

    private async Task IndexDocumentAsync(Document doc, CancellationToken ct)
    {
        try
        {
            var baseUrl = _config["AiService:BaseUrl"] ?? "http://localhost:8000";
            var client = _httpClient.CreateClient();
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(File.OpenRead(doc.StoragePath)), "file", doc.FileName);
            content.Add(new StringContent(doc.Id.ToString()), "document_id");
            var response = await client.PostAsync($"{baseUrl}/ingest", content, ct);
            if (response.IsSuccessStatusCode)
            {
                doc.IsIndexed = true;
                await _db.SaveChangesAsync(ct);
            }
        }
        catch { /* Log and continue */ }
    }
}
