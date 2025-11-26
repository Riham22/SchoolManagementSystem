using System.Text.RegularExpressions;

namespace SchoolManagementSystem.Shared.Utilities;

public static class Validators
{
    #region Password Validation

    public static (bool IsValid, string ErrorMessage) ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password cannot be empty");

        if (password.Length < Constants.Validation.MinPasswordLength)
            return (false, $"Password must be at least {Constants.Validation.MinPasswordLength} characters long");

        if (password.Length > Constants.Validation.MaxPasswordLength)
            return (false, $"Password cannot exceed {Constants.Validation.MaxPasswordLength} characters");

        if (!password.Any(char.IsUpper))
            return (false, "Password must contain at least one uppercase letter");

        if (!password.Any(char.IsLower))
            return (false, "Password must contain at least one lowercase letter");

        if (!password.Any(char.IsDigit))
            return (false, "Password must contain at least one digit");

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            return (false, "Password must contain at least one special character");

        return (true, string.Empty);
    }

    #endregion

    #region Email Validation

    public static (bool IsValid, string ErrorMessage) ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email cannot be empty");

        if (email.Length > Constants.Validation.MaxEmailLength)
            return (false, $"Email cannot exceed {Constants.Validation.MaxEmailLength} characters");

        if (!email.IsValidEmail())
            return (false, "Email format is invalid");

        return (true, string.Empty);
    }

    #endregion

    #region File Validation

    public static (bool IsValid, string ErrorMessage) ValidateFileSize(long fileSize, long? maxSize = null)
    {
        maxSize ??= Constants.FileUpload.MaxFileSize;

        if (fileSize <= 0)
            return (false, "File cannot be empty");

        if (fileSize > maxSize)
            return (false, $"File size cannot exceed {maxSize / 1024 / 1024}MB");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateFileExtension(string fileName, string[]? allowedExtensions = null)
    {
        allowedExtensions ??= Constants.FileUpload.AllowedExtensions;

        if (string.IsNullOrWhiteSpace(fileName))
            return (false, "File name cannot be empty");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (string.IsNullOrEmpty(extension))
            return (false, "File must have an extension");

        if (!allowedExtensions.Contains(extension))
            return (false, $"File type not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return (false, "File name cannot be empty");

        if (fileName.Length > Constants.Validation.MaxFileNameLength)
            return (false, $"File name cannot exceed {Constants.Validation.MaxFileNameLength} characters");

        var invalidChars = Path.GetInvalidFileNameChars();
        if (fileName.Any(invalidChars.Contains))
            return (false, "File name contains invalid characters");

        return (true, string.Empty);
    }

    #endregion

    #region Academic Validation

    public static (bool IsValid, string ErrorMessage) ValidateGrade(decimal? grade)
    {
        if (!grade.HasValue)
            return (true, string.Empty); // Allow null grades

        if (grade < Constants.Academic.MinGrade || grade > Constants.Academic.MaxGrade)
            return (false, $"Grade must be between {Constants.Academic.MinGrade} and {Constants.Academic.MaxGrade}");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateCredits(int credits)
    {
        if (credits < Constants.Academic.MinCreditsPerCourse || credits > Constants.Academic.MaxCreditsPerCourse)
            return (false, $"Credits must be between {Constants.Academic.MinCreditsPerCourse} and {Constants.Academic.MaxCreditsPerCourse}");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateSemester(string semester)
    {
        if (string.IsNullOrWhiteSpace(semester))
            return (false, "Semester cannot be empty");

        if (!Constants.Academic.Semesters.Contains(semester, StringComparer.OrdinalIgnoreCase))
            return (false, $"Invalid semester. Must be one of: {string.Join(", ", Constants.Academic.Semesters)}");

        return (true, string.Empty);
    }

    #endregion

    #region Date Validation

    public static (bool IsValid, string ErrorMessage) ValidateDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
            return (false, "Start date cannot be after end date");

        if (startDate < DateOnly.FromDateTime(DateTime.Today))
            return (false, "Start date cannot be in the past");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateDueDate(DateTime dueDate)
    {
        if (dueDate <= DateTime.UtcNow)
            return (false, "Due date must be in the future");

        return (true, string.Empty);
    }

    #endregion

    #region Business Rule Validation

    public static (bool IsValid, string ErrorMessage) ValidateStudentCount(int studentCount)
    {
        if (studentCount > Constants.Academic.MaxStudentsPerClass)
            return (false, $"Class cannot have more than {Constants.Academic.MaxStudentsPerClass} students");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateClassCount(int classCount)
    {
        if (classCount > Constants.Academic.MaxClassesPerTeacher)
            return (false, $"Teacher cannot have more than {Constants.Academic.MaxClassesPerTeacher} classes");

        return (true, string.Empty);
    }

    #endregion

    #region General Validation

    public static (bool IsValid, string ErrorMessage) ValidateRequiredString(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return (false, $"{fieldName} is required");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateStringLength(string value, string fieldName, int maxLength)
    {
        if (value.Length > maxLength)
            return (false, $"{fieldName} cannot exceed {maxLength} characters");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidatePositiveNumber(int value, string fieldName)
    {
        if (value <= 0)
            return (false, $"{fieldName} must be a positive number");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidatePositiveNumber(decimal value, string fieldName)
    {
        if (value <= 0)
            return (false, $"{fieldName} must be a positive number");

        return (true, string.Empty);
    }

    #endregion
}