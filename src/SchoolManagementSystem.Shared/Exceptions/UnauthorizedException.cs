using SchoolManagementSystem.Shared.Utilities;
namespace SchoolManagementSystem.Shared.Exceptions;

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Unauthorized access")
        : base(message, 401, Constants.ErrorCodes.Unauthorized)
    {
    }

    public UnauthorizedException(string message, Exception innerException)
        : base(message, innerException, 401, Constants.ErrorCodes.Unauthorized)
    {
    }
}