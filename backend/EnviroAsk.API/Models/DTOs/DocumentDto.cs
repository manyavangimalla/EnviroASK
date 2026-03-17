namespace EnviroAsk.API.Models.DTOs;

public record DocumentDto(Guid Id, string FileName, long FileSizeBytes, DateTime UploadedAt, bool IsIndexed);
