namespace Studyflow.DTO;

using Studyflow.Models;

public sealed record ExamHintPublic(string Hint, int Level);

public sealed record ExamQuestionS3Response(
    Guid Id,
    int Question,
    int SubQuestion,
    string QuestionUrl,
    string AnswerUrl,
    List<ExamHintPublic> Hints,
    int ExamYear,
    Semester ExamSemester,
    string ExamMoed
);

public sealed record ExamQuestionS3Responses(List<ExamQuestionS3Response> Data, int Count);
