namespace MeuBolso.Application.Auth.Dtos;

public sealed record UserResponse(
    string Id, 
    string FullName, 
    string Email, 
    DateTime CreatedAtUtc);
public sealed record AuthResponse(string 
    AccessToken, 
    string TokenType, 
    DateTime ExpiresAtUtc, 
    UserResponse User);
