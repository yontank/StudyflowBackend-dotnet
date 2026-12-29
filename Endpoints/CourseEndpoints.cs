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

        // POST
        group.MapPost("/", createCourse).RequireAuthorization("superuser");

        // DELETE
        group.MapDelete("/{courseId:guid}", deleteCourse).RequireAuthorization("superuser");
    }

    private static async Task<IResult> getCourses(StudyflowContext db)
    {
        return TypedResults.Ok(await db.Courses.ToListAsync());
    }
    private static async Task<IResult> createCourse(CourseDto courseDto, StudyflowContext db)
    {
        var course = new Course
        {
            Code = courseDto.Code,
            Name = courseDto.Name,
            ProfessorName = courseDto.ProfessorName
        };

        await db.Courses.AddAsync(course);
        await db.SaveChangesAsync();

        return TypedResults.Created($"/api/v1/courses/{course.Id}", course);
    }

    private static async Task<Results<Ok<Course>, NotFound>> getCourse(Guid courseId, StudyflowContext db)
    {
        var course = await db.Courses.FindAsync(courseId);

        if (course is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(course);
    }

    private static async Task<IResult> deleteCourse(Guid courseId, StudyflowContext db)
    {
        var course = await db.Courses.FindAsync(courseId);

        if (course is null)
        {
            return TypedResults.NotFound();
        }

        db.Courses.Remove(course);
        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }
}
