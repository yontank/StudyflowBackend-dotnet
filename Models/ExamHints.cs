using System.ComponentModel.DataAnnotations;

namespace Studyflow.Models;

public class ExamHints : BaseTable
{
    public required string Hint { get; set; }

    // Lowest is shown first.
    [Range(1, 3)]
    public required int Level { get; set; }

    public Guid QuestionId { get; set; }
    public ExamQuestion Question { get; set; } = null!;
}
