namespace EnviroAsk.API.Models.DTOs;

public record SourceCitation(string Text, int ChunkIndex, double Score);

public record QueryResponse(string Answer, IReadOnlyList<SourceCitation> Citations);
