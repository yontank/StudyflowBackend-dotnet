// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studyflow.Models;

// Same values as py-fsrs.
public enum State { Learning = 1, Review = 2, Relearning = 3 }

[Index(nameof(UserId), nameof(QuestionId), IsUnique = true)]
public class Card
{
    public int Id { get; set; }

    public required State State { get; set; }
    [Range(0, int.MaxValue)]
    public int? Step { get; set; }
    public double? Stability { get; set; }
    public double? Difficulty { get; set; }
    public DateTime? Due { get; set; }
    public DateTime? LastReviewed { get; set; }

    public Guid UserId { get; set; }
    public Users User { get; set; } = null!;

    public Guid QuestionId { get; set; }
    public ExamQuestion Question { get; set; } = null!;

    public List<ReviewLog> Reviews { get; set; } = [];
}
