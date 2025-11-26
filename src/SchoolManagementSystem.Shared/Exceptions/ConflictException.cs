
using SchoolManagementSystem.Shared.Utilities;
namespace SchoolManagementSystem.Shared.Exceptions;

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, 409, Constants.ErrorCodes.Conflict)
    {
    }

    public ConflictException(string message, Exception innerException)
        : base(message, innerException, 409, Constants.ErrorCodes.Conflict)
    {
    }

    public static ConflictException DuplicateEntry(string resourceName, string fieldName, object value)
    {
        var message = $"{resourceName} with {fieldName} '{value}' already exists.";
        return new ConflictException(message);
    }
}