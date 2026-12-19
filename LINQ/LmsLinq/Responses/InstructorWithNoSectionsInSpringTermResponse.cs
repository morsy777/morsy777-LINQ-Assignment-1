namespace LmsLinq.Responses;

public record InstructorWithNoSectionsInSpringTermResponse(
    string DepartmentCode,
    string FirstName,
    string LastName,
    string AcademicTitle
);