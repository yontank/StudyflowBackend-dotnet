namespace Studyflow.DTO;

using System.ComponentModel.DataAnnotations;

public sealed record CourseDto(
    [RegularExpression("^[0-9]{5}$")] string Code,
    [Required] string ProfessorName,
    [Required] string Name);
