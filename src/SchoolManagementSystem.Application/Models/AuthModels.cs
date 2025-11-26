using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Models;

public record UserDto(
    int Id,
    string Name,
    string Email,
    UserRole Role,
    DateTime CreatedDate);

public record CreateUserRequest(
    string Name,
    string Email,
    string Password,
    UserRole Role);

public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string RefreshToken, DateTime ExpiresAt, UserDto User);