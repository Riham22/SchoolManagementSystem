using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace SchoolManagementSystem.Shared.Utilities;

public static class Extensions
{
    #region String Extensions

    public static string ToCamelCase(this string str)
    {
        if (string.IsNullOrEmpty(str)) return str;
        return char.ToLowerInvariant(str[0]) + str[1..];
    }

    public static string ToPascalCase(this string str)
    {
        if (string.IsNullOrEmpty(str)) return str;
        return char.ToUpperInvariant(str[0]) + str[1..];
    }

    public static string ToBase64(this string plainText)
    {
        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(plainTextBytes);
    }

    public static string FromBase64(this string base64EncodedData)
    {
        var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
        return Encoding.UTF8.GetString(base64EncodedBytes);
    }

    public static string Truncate(this string value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value)) return value;
        return value.Length <= maxLength ? value : value[..maxLength] + suffix;
    }

    public static bool HasValue(this string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static string? NullIfEmpty(this string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public static string EnsureEndsWith(this string str, string ending)
    {
        if (str.EndsWith(ending))
            return str;
        return str + ending;
    }

    public static string EnsureStartsWith(this string str, string starting)
    {
        if (str.StartsWith(starting))
            return str;
        return starting + str;
    }

    public static string RemoveWhitespace(this string input)
    {
        return new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
    }

    public static string ToSlug(this string phrase)
    {
        var str = phrase.ToLowerInvariant();

        // Remove all accents
        var bytes = Encoding.GetEncoding("Cyrillic").GetBytes(str);
        str = Encoding.ASCII.GetString(bytes);

        // Invalid chars           
        str = Regex.Replace(str, @"[^a-z0-9\s-]", "");

        // Convert multiple spaces into one space   
        str = Regex.Replace(str, @"\s+", " ").Trim();

        // Replace spaces with hyphens
        str = Regex.Replace(str, @"\s", "-");

        return str;
    }

    public static string MaskEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return email;

        var parts = email.Split('@');
        if (parts.Length != 2) return email;

        var username = parts[0];
        var domain = parts[1];

        if (username.Length <= 2)
            return $"{username}***@{domain}";

        var maskedUsername = username[..2] + new string('*', username.Length - 2);
        return $"{maskedUsername}@{domain}";
    }

    public static string MaskPhoneNumber(this string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length < 4)
            return phoneNumber;

        var lastFour = phoneNumber[^4..];
        return new string('*', phoneNumber.Length - 4) + lastFour;
    }

    #endregion

    #region Validation Extensions

    public static bool IsValidEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            return Regex.IsMatch(email, Constants.RegexPatterns.Email,
                RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    public static bool IsValidPhoneNumber(this string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        return Regex.IsMatch(phoneNumber, Constants.RegexPatterns.Phone);
    }

    public static bool IsValidPassword(this string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < Constants.Validation.MinPasswordLength)
            return false;

        return Regex.IsMatch(password, Constants.RegexPatterns.Password);
    }

    public static bool IsValidEmployeeId(this string employeeId)
    {
        if (string.IsNullOrWhiteSpace(employeeId))
            return false;

        return Regex.IsMatch(employeeId, Constants.RegexPatterns.EmployeeId);
    }

    public static bool IsValidStudentId(this string studentId)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            return false;

        return Regex.IsMatch(studentId, Constants.RegexPatterns.StudentId);
    }

    public static bool IsValidCourseCode(this string courseCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode))
            return false;

        return Regex.IsMatch(courseCode, Constants.RegexPatterns.CourseCode);
    }

    #endregion

    #region DateTime Extensions

    public static DateOnly ToDateOnly(this DateTime dateTime)
    {
        return DateOnly.FromDateTime(dateTime);
    }

    public static DateTime ToDateTime(this DateOnly dateOnly)
    {
        return dateOnly.ToDateTime(TimeOnly.MinValue);
    }

    public static DateTime ToDateTime(this DateOnly dateOnly, TimeOnly time)
    {
        return dateOnly.ToDateTime(time);
    }

    public static string ToIsoString(this DateTime dateTime)
    {
        return dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    public static string ToDisplayDate(this DateTime dateTime)
    {
        return dateTime.ToString(Constants.DefaultValues.DefaultDateFormat);
    }

    public static string ToDisplayDateTime(this DateTime dateTime)
    {
        return dateTime.ToString(Constants.DefaultValues.DefaultDateTimeFormat);
    }

    public static string ToRelativeTime(this DateTime dateTime)
    {
        var timeSpan = DateTime.UtcNow - dateTime.ToUniversalTime();

        if (timeSpan.TotalSeconds < 60)
            return "just now";

        if (timeSpan.TotalMinutes < 60)
            return $"{(int)timeSpan.TotalMinutes} minute{(timeSpan.TotalMinutes >= 2 ? "s" : "")} ago";

        if (timeSpan.TotalHours < 24)
            return $"{(int)timeSpan.TotalHours} hour{(timeSpan.TotalHours >= 2 ? "s" : "")} ago";

        if (timeSpan.TotalDays < 30)
            return $"{(int)timeSpan.TotalDays} day{(timeSpan.TotalDays >= 2 ? "s" : "")} ago";

        if (timeSpan.TotalDays < 365)
            return $"{(int)(timeSpan.TotalDays / 30)} month{(timeSpan.TotalDays / 30 >= 2 ? "s" : "")} ago";

        return $"{(int)(timeSpan.TotalDays / 365)} year{(timeSpan.TotalDays / 365 >= 2 ? "s" : "")} ago";
    }

    public static int GetAcademicYear(this DateTime dateTime)
    {
        return dateTime.Month >= 8 ? dateTime.Year : dateTime.Year - 1;
    }

    public static bool IsWeekend(this DateTime dateTime)
    {
        return dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday;
    }

    public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek = DayOfWeek.Monday)
    {
        var diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
        return dt.AddDays(-1 * diff).Date;
    }

    public static DateTime EndOfWeek(this DateTime dt, DayOfWeek startOfWeek = DayOfWeek.Monday)
    {
        return dt.StartOfWeek(startOfWeek).AddDays(6);
    }

    public static DateTime StartOfMonth(this DateTime dt)
    {
        return new DateTime(dt.Year, dt.Month, 1);
    }

    public static DateTime EndOfMonth(this DateTime dt)
    {
        return dt.StartOfMonth().AddMonths(1).AddDays(-1);
    }

    #endregion

    #region Claims Principal Extensions

    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    public static string? GetUserEmail(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Email)?.Value;
    }

    public static string? GetUserRole(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Role)?.Value;
    }

    public static bool IsInAnyRole(this ClaimsPrincipal user, params string[] roles)
    {
        return roles.Any(user.IsInRole);
    }

    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        return user.IsInRole(Constants.Roles.Admin);
    }

    public static bool IsTeacher(this ClaimsPrincipal user)
    {
        return user.IsInRole(Constants.Roles.Teacher);
    }

    public static bool IsStudent(this ClaimsPrincipal user)
    {
        return user.IsInRole(Constants.Roles.Student);
    }

    public static List<string> GetUserRoles(this ClaimsPrincipal user)
    {
        return user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();
    }

    public static string? GetClaimValue(this ClaimsPrincipal user, string claimType)
    {
        return user.FindFirst(claimType)?.Value;
    }

    #endregion

    #region Collection Extensions

    public static bool IsNullOrEmpty<T>(this IEnumerable<T>? collection)
    {
        return collection == null || !collection.Any();
    }

    public static IEnumerable<T> EmptyIfNull<T>(this IEnumerable<T>? collection)
    {
        return collection ?? Enumerable.Empty<T>();
    }

    public static string JoinToString<T>(this IEnumerable<T> collection, string separator = ", ")
    {
        return string.Join(separator, collection);
    }

    public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
    {
        var seenKeys = new HashSet<TKey>();
        foreach (var element in source)
        {
            if (seenKeys.Add(keySelector(element)))
            {
                yield return element;
            }
        }
    }

    public static IEnumerable<T> ForEach<T>(this IEnumerable<T> source, Action<T> action)
    {
        foreach (var item in source)
        {
            action(item);
        }
        return source;
    }

    public static async Task<IEnumerable<T>> ForEachAsync<T>(this IEnumerable<T> source, Func<T, Task> asyncAction)
    {
        foreach (var item in source)
        {
            await asyncAction(item);
        }
        return source;
    }

    public static bool ContainsAll<T>(this IEnumerable<T> source, IEnumerable<T> values)
    {
        return values.All(source.Contains);
    }

    public static bool ContainsAny<T>(this IEnumerable<T> source, IEnumerable<T> values)
    {
        return values.Any(source.Contains);
    }

    public static IEnumerable<T> Paginate<T>(this IEnumerable<T> source, int pageNumber, int pageSize)
    {
        return source.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }

    public static Dictionary<TKey, TValue> ToDictionarySafe<T, TKey, TValue>(
        this IEnumerable<T> source,
        Func<T, TKey> keySelector,
        Func<T, TValue> valueSelector) where TKey : notnull
    {
        var dictionary = new Dictionary<TKey, TValue>();
        foreach (var item in source)
        {
            var key = keySelector(item);
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, valueSelector(item));
            }
        }
        return dictionary;
    }

    #endregion

    #region Type Conversion Extensions

    public static int ToInt(this string value, int defaultValue = 0)
    {
        return int.TryParse(value, out var result) ? result : defaultValue;
    }

    public static long ToLong(this string value, long defaultValue = 0)
    {
        return long.TryParse(value, out var result) ? result : defaultValue;
    }

    public static decimal ToDecimal(this string value, decimal defaultValue = 0)
    {
        return decimal.TryParse(value, out var result) ? result : defaultValue;
    }

    public static double ToDouble(this string value, double defaultValue = 0)
    {
        return double.TryParse(value, out var result) ? result : defaultValue;
    }

    public static float ToFloat(this string value, float defaultValue = 0)
    {
        return float.TryParse(value, out var result) ? result : defaultValue;
    }

    public static bool ToBool(this string value, bool defaultValue = false)
    {
        if (string.IsNullOrWhiteSpace(value)) return defaultValue;

        return value.ToLower() switch
        {
            "true" or "1" or "yes" or "y" => true,
            "false" or "0" or "no" or "n" => false,
            _ => bool.TryParse(value, out var result) ? result : defaultValue
        };
    }

    public static T? ToEnum<T>(this string value) where T : struct
    {
        if (Enum.TryParse<T>(value, true, out var result))
        {
            return result;
        }
        return null;
    }

    public static T? ToNullable<T>(this string value) where T : struct
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return null;
        }
    }

    #endregion

    #region File Extensions

    public static string GetFileExtension(this string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant();
    }

    public static string GetFileNameWithoutExtension(this string fileName)
    {
        return Path.GetFileNameWithoutExtension(fileName);
    }

    public static bool IsImageFile(this string fileName)
    {
        var extension = fileName.GetFileExtension();
        return Constants.FileUpload.AllowedImageExtensions.Contains(extension);
    }

    public static bool IsDocumentFile(this string fileName)
    {
        var extension = fileName.GetFileExtension();
        return Constants.FileUpload.AllowedDocumentExtensions.Contains(extension);
    }

    public static bool IsAssignmentFile(this string fileName)
    {
        var extension = fileName.GetFileExtension();
        return Constants.FileUpload.AllowedAssignmentExtensions.Contains(extension);
    }

    public static string GetContentType(this string fileName)
    {
        var extension = fileName.GetFileExtension();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            ".rtf" => "application/rtf",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".zip" => "application/zip",
            ".rar" => "application/x-rar-compressed",
            _ => "application/octet-stream"
        };
    }

    public static string SanitizeFileName(this string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(fileName
            .Where(ch => !invalidChars.Contains(ch))
            .ToArray());

        return sanitized.Truncate(Constants.Validation.MaxFileNameLength);
    }

    #endregion

    #region Numeric Extensions

    public static bool IsBetween(this int value, int min, int max)
    {
        return value >= min && value <= max;
    }

    public static bool IsBetween(this decimal value, decimal min, decimal max)
    {
        return value >= min && value <= max;
    }

    public static bool IsBetween(this double value, double min, double max)
    {
        return value >= min && value <= max;
    }

    public static string ToFileSize(this long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        var order = 0;
        double len = bytes;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    public static string ToPercentage(this decimal value)
    {
        return $"{value:F1}%";
    }

    public static string ToGradeLetter(this decimal grade)
    {
        return grade switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
    }

    #endregion

    #region Object Extensions

    public static bool IsNull(this object obj)
    {
        return obj == null;
    }

    public static bool IsNotNull(this object obj)
    {
        return obj != null;
    }

    public static string ToJson(this object obj, bool indented = false)
    {
        var options = new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = indented,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };

        return System.Text.Json.JsonSerializer.Serialize(obj, options);
    }

    public static T? FromJson<T>(this string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return default;
        }
    }

    public static T? Clone<T>(this T obj) where T : class
    {
        if (obj == null) return null;

        var json = obj.ToJson();
        return json.FromJson<T>();
    }

    #endregion

    #region Task Extensions

    public static async Task<T> WithTimeout<T>(this Task<T> task, TimeSpan timeout)
    {
        var delayTask = Task.Delay(timeout);
        var completedTask = await Task.WhenAny(task, delayTask);

        if (completedTask == delayTask)
            throw new TimeoutException("The operation has timed out.");

        return await task;
    }

    public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<bool>();
        await using (cancellationToken.Register(s => ((TaskCompletionSource<bool>)s!).TrySetResult(true), tcs))
        {
            if (task != await Task.WhenAny(task, tcs.Task))
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }

        return await task;
    }

    public static async Task<List<T>> WhenAllSequential<T>(this IEnumerable<Task<T>> tasks)
    {
        var results = new List<T>();
        foreach (var task in tasks)
        {
            results.Add(await task);
        }
        return results;
    }

    #endregion
}