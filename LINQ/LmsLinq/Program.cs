using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Responses;
using System.Runtime.InteropServices;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


#region From Q1 To Q5
// 01:
var today = new DateTime(2026, 3, 15);

var longestInactiveStudent = db.StudentList
    .Where(st => st.User.LastLoginAtUtc is null ||
        st.User.LastLoginAtUtc < today.AddDays(-30))
    .OrderBy(st => st.User.LastLoginAtUtc);

var longestInactiveStudentInQuery = from st in db.StudentList
                                    where st.User.LastLoginAtUtc is null ||
                                        st.User.LastLoginAtUtc < today.AddDays(-30)
                                    orderby st.User.LastLoginAtUtc
                                    select st;

//foreach (var student in longestInactiveStudentInQuery)
//{
//    Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName} " +
//        $"(Last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"})");
//}

//Console.WriteLine("\n-------------------------------\n");

//foreach (var student in longestInactiveStudentInQuery)
//{
//    Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName} " +
//        $"(Last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"})");
//}




// 02:
var lessons = db.LessonList
    .Where(l => l.Title.Contains("CS101"))
    .Select(l => new
    {
        l.Title,
        l.EstimatedMinutes
    })
    .OrderBy(l => l.Title);

var lessonsInQuery = from l in db.LessonList
                     where l.Title.Contains("CS101")
                     orderby l.Title
                     select new
                     {
                         l.Title,
                         l.EstimatedMinutes
                     };


//int count = 0;
//foreach (var lesson in lessons)
//{
//    ++count;
//    Console.WriteLine($"{count}. {lesson.Title} ({lesson.EstimatedMinutes} minutes)");
//}

//foreach (var lesson in lessonsInQuery)
//{
//    Console.WriteLine($"{lesson.Title} ({lesson.EstimatedMinutes} minutes)");
//}



// 03:
var emptySections = db.SectionList
    .Where(s => s.Term.TermCode == "2026-SPRING" && s.Enrollments.Count == 0)
    .Select(s => new
    {
        s.SectionCode,
        Title = s.Course.Title,
        s.Capacity
    });
    


//foreach (var section in emptySections)
//{
//    Console.WriteLine($"{section.SectionCode} {section.Title} (capacity {section.Capacity})");
//}



// 04:
var instructors = db.InstructorList
    .Where(i => i.Department.Code == "SE")
    .Select(i => new
    {
        i.HireDate,
        i.User.FirstName,
        i.User.LastName,
        i.AcademicTitle
    })
    .OrderBy(i => i.HireDate)
    .Take(5);



//foreach (var instructor in instructors)
//{
//    Console.WriteLine($"{instructor.HireDate.ToString("yyyy-MM-dd")} " +
//        $"{instructor.FirstName} {instructor.LastName}, ({instructor.AcademicTitle})");
//}



// 05:
var dayOrder = new Dictionary<char, int>
{
    ['S'] = 0, 
    ['U'] = 1, 
    ['M'] = 2, 
    ['T'] = 3, 
    ['W'] = 4,
    ['R'] = 5, 
    ['F'] = 6 
};

var student = db.EnrollmentList
    .Where(e => e.Student.StudentNumber == "S202500108"
        && e.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(e =>
        e.Section.MeetingSlots,
        (e, ms) => new StudentResonse(
            ms.DayCode,
            ms.StartTime,
            ms.EndTime,
            e.Section.SectionCode,
            e.Section.Location ?? "No location",
            e.Section.Course.Title
        )
    )
    .OrderBy(x => dayOrder[x.DayCode])
    .ThenBy(x => x.StartTime)
    .ThenBy(x => x.Location);

//foreach (var studentResponse in student)
//{
//    Console.WriteLine($"{studentResponse.DayCode} {studentResponse.StartTime} - {studentResponse.EndTime}" +
//        $" {studentResponse.SectionCode} {studentResponse.Course} @ {studentResponse.Location} ");
//}

#endregion

#region From Q6 To Q10

// 06:
var instructor = db.SectionInstructorList
    .Where(si => si.Instructor.EmployeeNumber == "EMP-2015-1000"
        && si.Section.Term.TermCode == "2026-SPRING")
    .Select(si => new InstructorResponse(
            si.Section.SectionCode,
            si.Section.Enrollments.Count,
            si.Section.Capacity,
            si.Section.Capacity == 0 ? 0 : (int)Math.Round((decimal)si.Section.Enrollments.Count / si.Section.Capacity * 100),
            si.Section.Enrollments.Count(e => e.WaitlistPosition is not null) 
        )
    );

//foreach (var instructorResponse in instructor)
//{
//    Console.WriteLine($"{instructorResponse.SectionCode} " +
//        $"{instructorResponse.EnrollmentCount}/{instructorResponse.Capacity} " +
//        $"({instructorResponse.FillPercentage}%) " +
//        $"waitlist {instructorResponse.waitlistCount}");
//}


// 07:
var paymentMethodDetails = db.PaymentMethodList
    .Select(pm => new PaymentMethodDetailsResponse(
        pm.Name,
        pm.Payments.Sum(p => p.Amount),
        pm.Payments.First().CurrencyCode,
        pm.Payments.Max(p => p.Amount)
    ));

//foreach (var detail in paymentMethodDetails)
//{
//    Console.WriteLine($"{detail.MethodName} {detail.TotalAmount} {detail.CurrencyCode} largest {detail.LargestAmount}");
//}


// 08:
var instructorsWithNoSections = db.InstructorList
    .Where(i => !db.SectionInstructorList
        .Any(si => si.InstructorId == i.Id 
            && si.Section.Term.TermCode == "2026-SPRING")
    )
    .Select(i => new InstructorWithNoSectionsInSpringTermResponse(
        i.Department.Code,
        i.User.FirstName,
        i.User.LastName,
        i.AcademicTitle ?? "TBA"
    ));

//foreach (var instructorWithNoSections in instructorsWithNoSections)
//{
//    Console.WriteLine($"{instructorWithNoSections.DepartmentCode} {instructorWithNoSections.FirstName} {instructorWithNoSections.LastName} ({instructorWithNoSections.AcademicTitle})");
//}


// 09:
var mixedSerachBox = db.DepartmentList
    .Where(d => d.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Select(d => new
    {
        d.Code,
        d.Name,
        Type = "Department"
    })
    .Concat(db.ProgramList
        .Where(p => p.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
        .Select(p => new
        {
            p.Code,
            p.Name,
            Type = "Program"
        })
    )
    .Concat(db.CourseList
        .Where(c => c.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
        .Select(c => new
        {
            c.Code,
            Name = c.Title,
            Type = "Course"
        })
    );

//Console.WriteLine($"{mixedSerachBox.Count()} results; Courses tab:");
//foreach (var item in mixedSerachBox.Where(item => item.Type.Equals("Course")))
//    Console.WriteLine($"{item.Code} {item.Name}");



// 10:
var freeSectionsSeats = db.SectionList
    .Where(s => s.Term.TermCode == "2026-SPRING"
        && s.Enrollments.Count(e => e.WaitlistPosition is null) < s.Capacity)
    .SelectMany(s =>
        s.Enrollments.Where(e => e.WaitlistPosition.HasValue && e.WaitlistPosition == 1),
        (s, e) => new FreeSectionSeatsResponse(
            s.SectionCode,
            e.Student.StudentNumber,
            e.WaitlistPosition 
        )
    ).Take(10);

//foreach (var section in freeSectionsSeats)
//{
//    Console.WriteLine($"{section.SectionCode}: promote {section.StudentNumber} (waitlist #{section.WaitlistPosition})");
//}

#endregion


#region From Q11 To Q15

// 11:
int pageNumber = 2;
int pageSize = 10;

var rosterPages = db.SectionList
    .Where(s => s.SectionCode == "CS101-T6-S1")
    .SelectMany(s =>
        s.Enrollments,
        (s, e) => new RosterPageResponse(
            e.Student.User.LastName,
            e.Student.User.FirstName
        )
    )
    .OrderBy(r => r.LastName)
    .ThenBy(r => r.FirstName)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

//foreach (var rosterPage in rosterPages)
//{
//    Console.Write($"{rosterPage.LastName}, {rosterPage.FirstName} |");
//}




// 12:
//var invoiceLines = db.InvoiceList
//    .Where(inv => inv.InvoiceNumber == "INV-2026-SPRING-S202100014" && inv.Items is not null)
//    .SelectMany(inv =>
//        inv.Items,
//        (inv, it) => new InvoiceLineResponse(
//            it.Description,
//            it.LineAmount,
//            inv.TotalAmount,
//            inv.PaidAmount,
//            inv.TotalAmount - inv.PaidAmount
//        )
//    );

var invoiceLines = db.InvoiceList
    .Where(inv => inv.InvoiceNumber == "INV-2026-SPRING-S202100014" && inv.Items is not null)
    .Select(inv => new InvoiceLineResponse(
            inv.TotalAmount,
            inv.PaidAmount,
            inv.TotalAmount - inv.PaidAmount,

            inv.Items.Select(it => new InvoiceLineDetails(
                it.Description,
                it.LineAmount
            ))
        )
    );


//foreach (var invoiceLine in invoiceLines)
//{
//    foreach (var item in invoiceLine.Items)
//    {
//        Console.WriteLine($"{item.Description}\t {item.LineAmount}");
//    }
//    Console.WriteLine($"Total {invoiceLine.TotalAmount} Paid {invoiceLine.PaidAmount} Remaining {invoiceLine.RemainingAmount}");
//}


// 13
var batches = db.InvoiceList
    .Where(inv => inv.TotalAmount > inv.PaidAmount)
    .Select(inv => new
    {
        inv.Student.User.Email,
    })
    .Distinct()
    .OrderBy(x => x.Email)
    .Chunk(100);

//foreach (var batch in batches)
//{
//    Console.Write($"batch of {batch.Length}: ");
//    foreach (var studentEmail in batch)
//    {
//        Console.Write($"{studentEmail.Email}   ");
//    }
//    Console.WriteLine("\n\n");
//}




// 14 (Honestly I can't solve the next query and GPT Helped me)
var studentProfile = db.StudentList
    .Single(s => s.StudentNumber == "S202400059");

var membership = db.ProgramMembershipList
    .Single(pm => pm.StudentId == studentProfile.Id);

var programCourses = db.ProgramCourseList
    .Where(pc => pc.ProgramId == membership.ProgramId);

var passedCoursesCount = programCourses.Count(pc =>
    db.EnrollmentList
        .Any(e => e.Student.Id == studentProfile.Id
            && e.Section.Course.Id == pc.CourseId
            && e.FinalScore >= e.Section.Course.PassingScore)
    );

var eligibleCourses = programCourses
    .Where(pc => 
        !db.EnrollmentList
            .Any(e =>
                e.Student.Id == studentProfile.Id
                && e.Section.Course.Id == pc.CourseId
                && e.FinalScore >= e.Section.Course.PassingScore)

        && db.CoursePrerequisiteList
            .Where(p => p.CourseId == pc.CourseId)
            .All(p =>
                db.EnrollmentList.Any(e =>
                    e.Student.Id == studentProfile.Id
                    && e.Section.Course.Id == p.PrerequisiteCourseId
                    && e.FinalScore >= e.Section.Course.PassingScore
                    && e.FinalScore >= p.MinimumGradePercent
                )
            )
    )
    .Select(pc => pc.Course.Code)
    .OrderBy(code => code)
    .ToList();

Console.WriteLine($"{membership.Program.Code}, passed {passedCoursesCount} courses");
Console.WriteLine(string.Join(", ", eligibleCourses));


// 15
var studentsOnPopation = db.EnrollmentList
    .Where(e => e.Student.CurrentGpa < 2.0m 
        && e.Section.Term.TermCode == "2026-SPRING"
        && e.AttendanceRecords.Any(a => a.AttendanceStatus.Code.Equals("ABSENT", StringComparison.OrdinalIgnoreCase))
    )
    .OrderBy(e => e.Student.StudentNumber)
    .ThenBy(e => e.Section.Course.Code);

//foreach (var studentOnPopation in studentsOnPopation)
//{
//    Console.WriteLine($"{studentOnPopation.Student.StudentNumber} " +
//        $"{studentOnPopation.Student.CurrentGpa} " +
//        $"{studentOnPopation.Section.Course.Code}");
//}
#endregion

#region From Q16 To Q20

// 16:
var studentsPerfectAttendance = db.EnrollmentList
    .Where(e => e.Section.Term.TermCode == "2025-SPRING"
        && e.AttendanceRecords.Count != 0
        && e.AttendanceRecords
            .All(a => a.MinutesLate == 0
                && a.AttendanceSession is not null
                && a.AttendanceStatus.Code.Equals("PRESENT", StringComparison.OrdinalIgnoreCase))
    )
    .Select(e => new
    {
        e.Student.StudentNumber,
        e.Section.Course.Code,
        CountOfSessions = e.AttendanceRecords.Count(a => a.AttendanceSession is not null)
    });


//foreach (var studentPerfectAttendance in studentsPerfectAttendance)
//{
//    Console.WriteLine($"{studentPerfectAttendance.StudentNumber} " +
//        $"{studentPerfectAttendance.Code} " +
//        $"({studentPerfectAttendance.CountOfSessions} sessions)");
//}


// 17:

var studentsAtRisk = db.EnrollmentList
    .Where(e => e.Student.CurrentGpa < 2.0m
        && e.Section.Term.TermCode == "2026-SPRING"
        && e.Student.Invoices.Any(i => i.TotalAmount > i.PaidAmount)
    )
    .Select(e => new
    {
        e.Student.StudentNumber,
        e.Student.CurrentGpa,
        Dept = e.Student.Invoices
            .Where(i => i.TotalAmount > i.PaidAmount)
            .Sum(i => i.TotalAmount - i.PaidAmount)
    })
    .Distinct()
    .OrderBy(s => s.CurrentGpa)
    .ThenByDescending(s => s.Dept);

//foreach (var studentAtRisk in studentsAtRisk)
//{
//    Console.WriteLine($"{studentAtRisk.StudentNumber}  GPA {studentAtRisk.CurrentGpa}  owes {studentAtRisk.Dept}");
//}





// 18:  GroupBy is a better here -> GroupBy CourseCode then take avg min max of finalScore

var hardestCourses = db.CourseList
    .Where(c => c.Sections.Any(s => s.Enrollments.Count != 0 && s.Term.TermCode == "2025-SPRING"))
    .Select(c => new
    {
        c.Code,
        AvgFinalScore = db.EnrollmentList
            .Where(e => e.Section.Course.Code == c.Code && e.Section.Term.TermCode == "2025-SPRING")
            .Average(e => e.FinalScore),
        MinFinalScore = db.EnrollmentList
            .Where(e => e.Section.Course.Code == c.Code && e.Section.Term.TermCode == "2025-SPRING")
            .Min(e => e.FinalScore),
        MaxFinalScore = db.EnrollmentList
            .Where(e => e.Section.Course.Code == c.Code && e.Section.Term.TermCode == "2025-SPRING")
            .Max(e => e.FinalScore)
    })
    .OrderBy(x => x.AvgFinalScore)
    .Take(5);


//foreach (var course in hardestCourses)
//{
//    Console.WriteLine($"{course.Code}  " +
//        $"avg {course.AvgFinalScore:F2}  " +
//        $"min {course.MinFinalScore:F2}  " +
//        $"max {course.MaxFinalScore:F2}");
//}






// 19:

var transcript = db.EnrollmentList
    .Where(e => e.Student.StudentNumber == "S202300178"
        && e.FinalGrade is not null)
    .Select(e => new TranscriptResponse(
        e.Section.Term.TermCode,
        e.Section.Course.Code,
        e.FinalGrade!,
        e.Section.Course.CreditHours
    ))
    .OrderBy(e => e.TermCode)
    .ThenBy(e => e.CourseCode);

//foreach (var grade in transcript)
//{
//    Console.WriteLine($"{grade.TermCode} {grade.CourseCode} {grade.FinalGrade} {grade.CreditHours}h");
//}





// 20:

//var CorsesNeedExtraSectionsNextTerm = db.SectionList
//    .Where(s => s.Term.TermCode == "2026-SPRING"
//        && s.Enrollments.Any(e => e.WaitlistPosition is not null)
//        && s.Enrollments.Count / s.Capacity >= 80
//    )
//    .Select(s => new
//    {
//        s.SectionCode,
//        s.Enrollments.Count,
//        s.Capacity,
//        FillPercentage = (int)Math.Round((decimal)s.Enrollments.Count / s.Capacity * 100)
//    });

var CorsesNeedExtraSectionsNextTerm = db.CourseList
    .Where(c => 
        c.Sections
            .Any(s => s.Term.TermCode == "2026-SPRING" && s.Enrollments.Any(e => e.WaitlistPosition is not null))
        &&
        c.Sections
            .Where(s => s.Term.TermCode == "2026-SPRING")
            .All(s => s.Enrollments.Count(e => e.EnrollmentStatus.Code != "WAITLISTED") *100 / s.Capacity >= 80)
    )
    .Select(c => new
    {
        c.Code,
        SectionsCount = c.Sections.Count(s => s.Term.TermCode == "2026-SPRING")
    })
    .OrderBy(x => x.SectionsCount);

//foreach (var course in CorsesNeedExtraSectionsNextTerm)
//{
//    Console.WriteLine($"{course.Code}: {course.SectionsCount}");
//}

#endregion