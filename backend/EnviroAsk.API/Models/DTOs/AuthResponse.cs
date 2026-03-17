namespace EnviroAsk.API.Models.DTOs;

public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);
