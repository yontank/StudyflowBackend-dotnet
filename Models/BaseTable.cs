// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Studyflow.Models;

public abstract class BaseTable
{
    public Guid Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // TODO: update this in DbContext.SaveChanges, nothing does it automatically.
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
}
