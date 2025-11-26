namespace SchoolManagementSystem.Application.Interfaces;

public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
    DateOnly Today { get; }
    TimeOnly CurrentTime { get; }

    DateTime ConvertToTimeZone(DateTime dateTime, string timeZoneId);
    DateOnly GetAcademicYearStart();
    DateOnly GetAcademicYearEnd();
    string GetCurrentSemester();
    bool IsWithinAcademicYear(DateOnly date);
}

public interface ISchoolCalendarService
{
    Task<bool> IsSchoolDayAsync(DateOnly date);
    Task<bool> IsHolidayAsync(DateOnly date);
    Task<IEnumerable<DateOnly>> GetHolidaysAsync(int year);
    Task<IEnumerable<DateOnly>> GetSchoolDaysAsync(DateOnly startDate, DateOnly endDate);
}