using apbd09.Models;

namespace apbd09.DTOs;

public class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public bool IsActive { get; set; }
    public List<EnrollmentDto> Enrollments { get; set; } = null!;
    public List<SubmissionDto> Submissions { get; set; } = null!;
}