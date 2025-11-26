using SchoolManagementSystem.Shared.Utilities;
namespace SchoolManagementSystem.Shared.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key {key} was not found.", 404, Constants.ErrorCodes.NotFound)
    {
    }

    public NotFoundException(string message)
        : base(message, 404, Constants.ErrorCodes.NotFound)
    {
    }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException, 404, Constants.ErrorCodes.NotFound)
    {
    }
}