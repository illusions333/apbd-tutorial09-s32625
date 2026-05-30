namespace apbd09.DTOs;

public class EnrollmentDto
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public DateOnly EnrolledAt { get; set; }

    public string Status { get; set; } = null!;

    public CourseDashboardDto Course { get; set; } = null!;
}