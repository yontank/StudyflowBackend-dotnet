namespace Studyflow.DTO;

using System.ComponentModel.DataAnnotations;
using Studyflow.Models;

public record CourseDto(
    [RegularExpression("^[0-9]{5}$")] string Code,
    [Required] string ProfessorName,
    [Required] string Name
);

public sealed record CoursePublic(
    Guid Id,
    DateTime? CreatedAt,
    int ExamsAmount,
    string ProfessorName,
    string Code,
    string Name
) : CourseDto(Code, ProfessorName, Name)
{
    public CoursePublic(Course course, int examsAmount)
        : this(
            course.Id,
            course.CreatedAt,
            examsAmount,
            course.ProfessorName,
            course.Code,
            course.Name
        ) { }
}

public sealed record CoursesPublic([Required] List<CoursePublic> data, [Required] int count);

public sealed record CourseDashboard(
    [Required] int TotalCardsDue,
    [Required] int SessionCardsDue,
    [Required] List<GroupChartbarInformation> BestGroups,
    [Required] List<GroupChartbarInformation> PracticeLog
);
