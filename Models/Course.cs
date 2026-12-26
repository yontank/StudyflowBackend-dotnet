// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Studyflow.Models;

public class Course : BaseTable
{
    public required string Name { get; set; }

    [RegularExpression("^[0-9]{5}$")]
    public required string Code { get; set; }
    public required string ProfessorName { get; set; }

    public List<Exam> Exams { get; set; } = [];
    public List<CourseGroupMajor> MajorGroups { get; set; } = [];
}
