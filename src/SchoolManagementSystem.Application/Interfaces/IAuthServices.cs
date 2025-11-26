using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Interfaces;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public interface IJwtProvider
{
    string GenerateToken(UserDto user);
    string GenerateRefreshToken();
    (string userId, string role)? ValidateToken(string token);
}

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(string name, string email, string password, UserRole role);
    Task<Result<AuthResponse>> LoginAsync(string email, string password);
    Task<Result<AuthResponse>> RefreshTokenAsync(string token, string refreshToken);
    Task<Result> RevokeTokenAsync(string token);
}