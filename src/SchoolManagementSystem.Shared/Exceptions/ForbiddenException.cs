using SchoolManagementSystem.Shared.Utilities;
namespace SchoolManagementSystem.Shared.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Access forbidden")
        : base(message, 403, Constants.ErrorCodes.Forbidden)
    {
    }

    public ForbiddenException(string message, Exception innerException)
        : base(message, innerException, 403, Constants.ErrorCodes.Forbidden)
    {
    }
}