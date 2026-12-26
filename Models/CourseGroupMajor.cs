// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore;

namespace Studyflow.Models;

[Index(nameof(CourseId), nameof(Name), IsUnique = true)]
public class CourseGroupMajor : BaseTable
{
    public required string Name { get; set; }

    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public List<CourseGroupMinor> MinorGroups { get; set; } = [];
}
