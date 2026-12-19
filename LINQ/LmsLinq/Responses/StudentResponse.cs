namespace LmsLinq.Responses;

public record StudentResonse(
    char DayCode,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string SectionCode,
    string Location,
    string Course
);
