namespace LmsLinq.Responses;

public record TranscriptResponse(
    string TermCode,
    string CourseCode,
    string FinalGrade,
    decimal CreditHours
);