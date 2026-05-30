using apbd09.DTOs;

namespace apbd09.Services;

public interface ISubmissionService
{
    Task PostSubmissionAsync(CreateSubmissionDto submission);
    Task GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto);
    Task DeleteSubmissionAsync(int idSubmission);
}