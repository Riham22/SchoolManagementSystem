using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Features.Auth.Commands;

public record RegisterCommand : IRequest<Result<AuthResponse>>
{
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public UserRole Role { get; init; }
}