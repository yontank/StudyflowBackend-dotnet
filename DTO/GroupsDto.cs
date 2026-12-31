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
