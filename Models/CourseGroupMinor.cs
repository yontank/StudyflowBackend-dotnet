// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore;

namespace Studyflow.Models;

[Index(nameof(MajorGroupId), nameof(Name), IsUnique = true)]
public class CourseGroupMinor : BaseTable
{
    public required string Name { get; set; }

    public Guid MajorGroupId { get; set; }
    public CourseGroupMajor MajorGroup { get; set; } = null!;

    public List<ExamQuestion> Questions { get; set; } = [];
}
