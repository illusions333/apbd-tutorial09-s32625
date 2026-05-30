namespace apbd09.DTOs;

public class CourseDashboardDto
{
    public int CourseId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; }
}