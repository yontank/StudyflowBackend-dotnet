namespace Studyflow.DTO;

using System.ComponentModel.DataAnnotations;

public sealed record UserDto(
    [Required] [EmailAddress] string Email,
    [Required] Guid Id,
    [Required] bool IsActive,
    [Required] bool IsSuperuser,
    [Required] string FullName,
    string? Picture
);
