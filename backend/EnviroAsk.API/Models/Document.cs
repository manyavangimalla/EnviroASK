namespace EnviroAsk.API.Models;

public class Document
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; }
    public bool IsIndexed { get; set; }

    public User User { get; set; } = null!;
}
