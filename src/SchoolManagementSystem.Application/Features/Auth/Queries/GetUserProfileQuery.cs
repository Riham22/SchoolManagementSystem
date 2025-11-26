using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Auth.Queries;

public record GetUserProfileQuery : IRequest<Result<UserDto>>
{
    public int UserId { get; init; }
}

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserProfileQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (user == null)
            return Result<UserDto>.Failure("User not found" );

        var userDto = new UserDto(
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.CreatedDate
        );

        return Result<UserDto>.Success(userDto);
    }
}