// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Studyflow.Models;

public enum Semester { A, B, C }

public class Exam : BaseTable
{
    [MaxLength(255)]
    public required string Name { get; set; }
    public required Semester Semester { get; set; }

    [MaxLength(10)]
    public required string Moed { get; set; }
    [Range(1900, int.MaxValue)]
    public required int Year { get; set; }

    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public List<ExamQuestion> Questions { get; set; } = [];
}
