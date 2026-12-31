namespace Studyflow.DTO;

public sealed record GroupChartbarInformation(string Name, int Value);

public sealed record MajorGroupProgress(
    Guid Id,
    string MajorGroup,
    int Total,
    int Completed,
    int Percentage
);

public sealed record MajorGroupsProgress(List<MajorGroupProgress> Data, int Count);

public sealed record CourseGroupMinorBase(Guid Id, string Name);

// A major group with its minor groups; JSON key "minor", as in Python.
public sealed record CourseGroupPublic(Guid Id, string Name, List<CourseGroupMinorBase> Minor);

// No count, as in Python's CourseGroupsPublic.
public sealed record CourseGroupsPublic(List<CourseGroupPublic> Data);
