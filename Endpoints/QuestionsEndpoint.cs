using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studyflow.DTO;

namespace Studyflow.Endpoints;

sealed class QuestionsEndpoint
{
    // How many questions one press of "Practice" returns.
    public const int QuestionsLimit = 6;

    // Places kept for never-practised questions, so a backlog of due cards can't hide new ones.
    private const int newSlots = 2;

    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/questions").WithTags("questions");

        group.MapGet("/due", getDue);
    }

    private static async Task<Results<Ok<ExamQuestionS3Responses>, NotFound>> getDue(
        [FromQuery(Name = "course_id")] Guid courseId,
        [MaxLength(20)] Guid[]? group,
        ClaimsPrincipal user,
        StudyflowContext db,
        IAmazonS3 s3,
        IConfiguration config,
        IHostEnvironment env
    )
    {
        var userId = Guid.Parse(user.FindFirstValue("user_id")!);

        if (!await db.Courses.AnyAsync(c => c.Id == courseId))
        {
            return TypedResults.NotFound();
        }

        // The course's questions, with their exam and hints loaded.
        var questions = db
            .ExamQuestions.Include(q => q.Exam)
            .Include(q => q.Hints)
            .Where(q => q.Exam.CourseId == courseId);

        if (group is { Length: > 0 })
        {
            // Every group id must be a minor group of this course.
            var found = await db.CourseGroupMinors.CountAsync(m =>
                m.MajorGroup.CourseId == courseId && group.Contains(m.Id)
            );
            if (found != group.Distinct().Count())
            {
                return TypedResults.NotFound();
            }

            questions = questions.Where(q => q.GroupId != null && group.Contains(q.GroupId.Value));
        }

        // New: no card from this user yet, in exam order.
        var newQuestions = questions
            .Where(q => !q.Cards.Any(c => c.UserId == userId))
            .OrderBy(q => q.Exam.Year)
            .ThenBy(q => q.Exam.Moed);

        // Due: this user's card is due, most overdue first.
        var dueQuestions = questions
            .Where(q => q.Cards.Any(c => c.UserId == userId && c.Due <= DateTime.UtcNow))
            .OrderBy(q => q.Cards.Where(c => c.UserId == userId).Min(c => c.Due));

        // Due first, but keep newSlots places for new ones. Not enough due: fill with new.
        var news = await newQuestions.Take(newSlots).ToListAsync();
        var dues = await dueQuestions.Take(QuestionsLimit - news.Count).ToListAsync();
        if (news.Count + dues.Count < QuestionsLimit)
        {
            news = await newQuestions.Take(QuestionsLimit - dues.Count).ToListAsync();
        }

        var bucket = config["S3:Bucket"];
        // Local RustFS has no TLS; real S3 is HTTPS.
        var protocol = env.IsDevelopment() ? Protocol.HTTP : Protocol.HTTPS;
        var data = new List<ExamQuestionS3Response>();
        foreach (var q in dues.Concat(news))
        {
            data.Add(
                new ExamQuestionS3Response(
                    q.Id,
                    q.Question,
                    q.SubQuestion,
                    await presign(s3, bucket, q.QuestionKey, protocol),
                    await presign(s3, bucket, q.AnswerKey, protocol),
                    q.Hints.OrderBy(h => h.Level)
                        .Select(h => new ExamHintPublic(h.Hint, h.Level))
                        .ToList(),
                    q.Exam.Year,
                    q.Exam.Semester,
                    q.Exam.Moed
                )
            );
        }

        return TypedResults.Ok(new ExamQuestionS3Responses(data, data.Count));
    }

    // The SDK signs https:// unless told otherwise, even when ServiceURL is http://.
    private static Task<string> presign(
        IAmazonS3 s3,
        string? bucket,
        string key,
        Protocol protocol
    ) =>
        s3.GetPreSignedURLAsync(
            new GetPreSignedUrlRequest
            {
                BucketName = bucket,
                Key = key,
                Expires = DateTime.UtcNow.AddHours(1),
                Protocol = protocol,
            }
        );
}
