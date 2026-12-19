namespace LmsLinq.Responses;

public record FreeSectionSeatsResponse(
    string SectionCode,
    string StudentNumber,
    int? WaitlistPosition
);
