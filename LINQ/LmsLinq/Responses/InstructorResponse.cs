namespace LmsLinq.Responses;

public record InstructorResponse(
    string SectionCode,
    int EnrollmentCount,
    int Capacity,
    decimal FillPercentage,
    int waitlistCount
);