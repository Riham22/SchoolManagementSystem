namespace SchoolManagementSystem.Shared.Exceptions;

public class AppException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public Dictionary<string, object>? AdditionalData { get; }

    public AppException(string message, int statusCode = 500, string errorCode = "INTERNAL_ERROR", Dictionary<string, object>? additionalData = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        AdditionalData = additionalData;
    }

    public AppException(string message, Exception innerException, int statusCode = 500, string errorCode = "INTERNAL_ERROR", Dictionary<string, object>? additionalData = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        AdditionalData = additionalData;
    }

    public static AppException BadRequest(string message, string errorCode = "BAD_REQUEST", Dictionary<string, object>? additionalData = null)
    {
        return new AppException(message, 400, errorCode, additionalData);
    }

    public static AppException Unauthorized(string message = "Unauthorized access", string errorCode = "UNAUTHORIZED")
    {
        return new AppException(message, 401, errorCode);
    }

    public static AppException Forbidden(string message = "Access forbidden", string errorCode = "FORBIDDEN")
    {
        return new AppException(message, 403, errorCode);
    }

    public static AppException NotFound(string resourceName, object key, string errorCode = "NOT_FOUND")
    {
        var message = $"{resourceName} with key {key} was not found.";
        return new AppException(message, 404, errorCode);
    }

    public static AppException Conflict(string message, string errorCode = "CONFLICT", Dictionary<string, object>? additionalData = null)
    {
        return new AppException(message, 409, errorCode, additionalData);
    }
}