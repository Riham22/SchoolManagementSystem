using SchoolManagementSystem.Application.Interfaces;

namespace SchoolManagementSystem.Infrastructure.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly CurrentTime => TimeOnly.FromDateTime(DateTime.Now);

    public DateTime ConvertToTimeZone(DateTime dateTime, string timeZoneId)
    {
        try
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(dateTime.ToUniversalTime(), timeZone);
        }
        catch (TimeZoneNotFoundException)
        {

            return dateTime.ToUniversalTime();
        }
    }

    public DateOnly GetAcademicYearStart()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return today.Month >= 8 ? new DateOnly(today.Year, 8, 1) : new DateOnly(today.Year - 1, 8, 1);
    }

    public DateOnly GetAcademicYearEnd()
    {
        var start = GetAcademicYearStart();
        return start.AddYears(1).AddDays(-1);
    }

    public string GetCurrentSemester()
    {
        var month = DateTime.Today.Month;
        return month switch
        {
            >= 1 and <= 5 => "Spring",
            >= 6 and <= 7 => "Summer",
            _ => "Fall"
        };
    }

    public bool IsWithinAcademicYear(DateOnly date)
    {
        var start = GetAcademicYearStart();
        var end = GetAcademicYearEnd();
        return date >= start && date <= end;
    }
}