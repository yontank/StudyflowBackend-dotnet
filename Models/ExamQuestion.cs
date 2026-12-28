// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studyflow.Models;

public class ExamQuestion : BaseTable
{
    [Range(1, int.MaxValue)]
    public required int Question { get; set; }
    public int SubQuestion { get; set; } = 1;

    // S3 keys
    public required string QuestionKey { get; set; }
    public required string AnswerKey { get; set; }

    public Guid ExamId { get; set; }
    public Exam Exam { get; set; } = null!;
    public Guid? GroupId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public CourseGroupMinor? Group { get; set; }

    public List<Card> Cards { get; set; } = [];
    public List<ExamHints> Hints { get; set; } = [];
}
