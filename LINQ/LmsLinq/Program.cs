using LmsLinq;
using LmsLinq.Data;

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



foreach (var instructor in instructors)
{
    Console.WriteLine($"{instructor.HireDate.ToString("yyyy-MM-dd")} " +
        $"{instructor.FirstName} {instructor.LastName}, ({instructor.AcademicTitle})");
}

#endregion