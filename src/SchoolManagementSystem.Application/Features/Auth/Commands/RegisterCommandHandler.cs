using MediatR;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Validation
        if (await _userRepository.GetByEmailAsync(request.Email, cancellationToken) != null)
        {
            return Result<AuthResponse>.Failure("User with this email already exists.");
        }

        // Create user
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Role = request.Role
        };

        await _userRepository.AddAsync(user, cancellationToken);

        // Generate token
        var userDto = new UserDto(user.Id, user.Name, user.Email, user.Role, user.CreatedDate);
        var token = _jwtProvider.GenerateToken(userDto);
        var refreshToken = _jwtProvider.GenerateRefreshToken();

        var authResponse = new AuthResponse(token, refreshToken, DateTime.UtcNow.AddHours(24), userDto);

        return Result<AuthResponse>.Success(authResponse);
    }
}