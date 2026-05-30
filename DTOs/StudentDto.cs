namespace apbd09.DTOs;

public class StudentDto
{
    public string IndexNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
}