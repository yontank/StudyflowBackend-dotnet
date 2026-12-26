// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Studyflow.Models;

// Same values as py-fsrs.
public enum Rating { Again = 1, Hard = 2, Good = 3, Easy = 4 }

public class ReviewLog : BaseTable
{
    public required Rating Rating { get; set; }
    public required DateTime ReviewDatetime { get; set; }
    public int? ReviewDuration { get; set; }

    public int CardId { get; set; }
    public Card Card { get; set; } = null!;
}
