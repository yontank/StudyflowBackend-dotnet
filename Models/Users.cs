// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studyflow.Models;

[Index(nameof(Email), IsUnique = true)]
[Index(nameof(googleSub), IsUnique = true)]
public class Users
{
    public Guid Id { get; set; }

    [EmailAddress]
    [MaxLength(255)]
    public required string Email { get; set; }
    public bool IsActive { get; set; } = true;
    public bool isSuperuser { get; set; }
    [MaxLength(255)]
    public required string FullName { get; set; }

    [MaxLength(255)]
    public string? Picture { get; set; }

    [MaxLength(255)]

    public required string googleSub { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public List<Card> Cards { get; set; } = [];

}
