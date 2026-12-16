using LmsLinq;
using LmsLinq.Data;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


var instructors = db.DepartmentList
    .Where(d => d.Code == "CS")
    .SelectMany(d => d.Courses)
    .SelectMany(c => c.Sections)
    .Where(s => s.Term.TermCode == "2026-SPRING")
    .SelectMany(s => s.Instructors)
    .Select(i => $"{i.Instructor.User.FirstName} {i.Instructor.User.LastName}")
    .Distinct();

foreach (var instructor in instructors)
{
    Console.WriteLine(instructor);
}