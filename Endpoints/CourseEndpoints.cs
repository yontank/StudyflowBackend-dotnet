using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Studyflow.DTO;
using Studyflow.Models;

namespace Studyflow.Endpoints;

public class CourseEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/courses").WithTags("Course");

        // GET
        group.MapGet("/{courseId:guid}", getCourse);
        group.MapGet("/", getCourses);
        group.MapGet("{courseId:guid}/completed", getGroupsComplete);
        group.MapGet("{courseId:guid}/groups", getCourseGroups);

        // POST
        group.MapPost("/", createCourse).RequireAuthorization("superuser");

        // DELETE
        group.MapDelete("/{courseId:guid}", deleteCourse).RequireAuthorization("superuser");
    }

    private static async Task<IResult> getGroupsComplete(
        Guid courseId,
        StudyflowContext db,
        ClaimsPrincipal user
    )
    {
        var userId = Guid.Parse(user.FindFirstValue("user_id")!);

        if (!await db.Courses.AnyAsync(c => c.Id == courseId))
        {
            return TypedResults.NotFound();
        }

        var rows = await db
            .ExamQuestions.Where(q => q.Group!.MajorGroup.CourseId == courseId)
            .GroupBy(q => new { q.Group!.MajorGroup.Id, q.Group.MajorGroup.Name })
            .Select(g => new
            {
                g.Key.Id,
                g.Key.Name,
                Total = g.Count(),
                Completed = g.Count(q =>
                    q.Cards.Any(c => c.UserId == userId && c.Due > DateTime.UtcNow)
                ),
            })
            .ToListAsync();

        var data = rows.Select(r => new MajorGroupProgress(
                r.Id,
                r.Name,
                r.Total,
                r.Completed,
                r.Completed * 100 / r.Total
            ))
            .ToList();

        return TypedResults.Ok(new MajorGroupsProgress(data, data.Count));
    }

    private static async Task<IResult> getCourses(
        StudyflowContext db,
        int skip = 0,
        int limit = 100
    )
    {
        var courses = await db
            .Courses.OrderByDescending(c => c.CreatedAt)
            .Skip(skip)
            .Take(limit)
            .Select(c => new CoursePublic(
                Id: c.Id,
                CreatedAt: c.CreatedAt,
                ExamsAmount: c.Exams.Count,
                ProfessorName: c.ProfessorName,
                Code: c.Code,
                Name: c.Name
            ))
            .ToListAsync();

        var count = await db.Courses.CountAsync();

        return TypedResults.Ok(new CoursesPublic(Data: courses, Count: count));
    }

    private static async Task<IResult> createCourse(CourseDto courseDto, StudyflowContext db)
    {
        var course = new Course
        {
            Code = courseDto.Code,
            Name = courseDto.Name,
            ProfessorName = courseDto.ProfessorName,
        };

        await db.Courses.AddAsync(course);
        await db.SaveChangesAsync();

        return TypedResults.Created(
            $"/api/v1/courses/{course.Id}",
            new CoursePublic(course, course.Exams.Count)
        );
    }

    private static async Task<Results<Ok<CourseDashboard>, NotFound>> getCourse(
        Guid courseId,
        StudyflowContext db,
        ClaimsPrincipal user
    )
    {
        var userId = Guid.Parse(user.FindFirstValue("user_id")!);
        var course = await db.Courses.FindAsync(courseId);

        if (course is null)
        {
            return TypedResults.NotFound();
        }

        var due = await db
            .ExamQuestions.Where(q => q.Exam.CourseId == courseId)
            .CountAsync(q =>
                q.Cards.Where(c => c.UserId == userId).All(c => c.Due <= DateTime.UtcNow)
            );

        var bestGroups = await db
            .ExamQuestions.Where(q =>
                q.Exam.CourseId == courseId
                && q.Exam.Year >= DateTime.UtcNow.Year - 3
                && q.GroupId != null
            )
            .GroupBy(q => q.Group!.Name)
            .OrderByDescending(g => g.Count())
            .Take(6)
            .Select(g => new GroupChartbarInformation(g.Key, g.Count()))
            .ToListAsync();

        var practiceLog = await db
            .ReviewLogs.Where(rl =>
                rl.Card.UserId == userId
                && rl.Card.Question.Exam.CourseId == courseId
                && rl.CreatedAt >= DateTime.UtcNow.AddDays(-7)
            )
            .GroupBy(rl => rl.CreatedAt.Date)
            .OrderBy(g => g.Key)
            .Select(g => new GroupChartbarInformation(
                g.Key.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                g.Count()
            ))
            .ToListAsync();

        var result = new CourseDashboard(
            due,
            Math.Min(due, QuestionsEndpoint.QuestionsLimit),
            bestGroups,
            practiceLog
        );
        return TypedResults.Ok(result);
    }

    // Returns the deleted course with 200, like Python.
    private static async Task<Results<Ok<CoursePublic>, NotFound>> deleteCourse(
        Guid courseId,
        StudyflowContext db
    )
    {
        var course = await db.Courses.FindAsync(courseId);

        if (course is null)
        {
            return TypedResults.NotFound();
        }

        // Counted first: the course's exams are deleted with it.
        var examsAmount = await db.Exams.CountAsync(e => e.CourseId == courseId);

        db.Courses.Remove(course);
        await db.SaveChangesAsync();

        return TypedResults.Ok(new CoursePublic(course, examsAmount));
    }

    private static async Task<IResult> getCourseGroups(StudyflowContext db, Guid courseId)
    {
        if (await db.Courses.FindAsync(courseId) is null)
        {
            return TypedResults.NotFound();
        }

        var groups = await db
            .CourseGroupMajors.Where(cgm => cgm.CourseId == courseId)
            .Select(e => new CourseGroupPublic(
                e.Id,
                e.Name,
                e.MinorGroups.Select(m => new CourseGroupMinorBase(m.Id, m.Name)).ToList()
            ))
            .ToListAsync();

        return TypedResults.Ok(new CourseGroupsPublic(groups));
    }
}
