using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Enums;
using SchoolManagementSystem.Shared.DTOs;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.Application.Features.Users.Queries;

public record GetAllUsersQuery : IRequest<Result<PaginatedResponse<UserDto>>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Role { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<PaginatedResponse<UserDto>>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<PaginatedResponse<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetUsersWithDetailsAsync(cancellationToken);


        if (!string.IsNullOrEmpty(request.Role) && Enum.TryParse<UserRole>(request.Role, out var role))
        {
            users = users.Where(u => u.Role == role);
        }

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            users = users.Where(u => u.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   u.Email.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = users.Count();
        var pagedUsers = users
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role, u.CreatedDate))
            .ToList();

        var response = new PaginatedResponse<UserDto>
        {
            Items = pagedUsers,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };

        return Result<PaginatedResponse<UserDto>>.Success(response);
    }
}