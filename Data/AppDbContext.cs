using Microsoft.EntityFrameworkCore;
using Studyflow.Models;

public class StudyflowContext(DbContextOptions<StudyflowContext> options) : DbContext(options)
{
    public DbSet<Users> Users => Set<Users>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<CourseGroupMajor> CourseGroupMajors => Set<CourseGroupMajor>();
    public DbSet<CourseGroupMinor> CourseGroupMinors => Set<CourseGroupMinor>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<ExamHints> ExamHints => Set<ExamHints>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<ReviewLog> ReviewLogs => Set<ReviewLog>();

    // The Python app's tables are the lowercased class names: ExamQuestion -> examquestion
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.ClrType.Name.ToLowerInvariant());
        }
    }
}
