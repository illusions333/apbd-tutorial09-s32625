using apbd09.Data;
using apbd09.DTOs;
using apbd09.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd09.Services;

public class StudentsService : IStudentsService
{
    private readonly UniversityTasksDbContext _context;
    public StudentsService(UniversityTasksDbContext context)
    {
        _context = context;
    }
    
    public async Task<StudentDashboardDto> GetStudentDashboardAsync(int idStudent)
    {
        var student = await _context.Students.AsNoTracking()
            .Include(s => s.Submissions)
            .ThenInclude(s => s.Assignment)
            .Include(s => s.Enrollments)
            .ThenInclude(s => s.Course)
            .FirstOrDefaultAsync(s => s.StudentId == idStudent);
        if (student == null)
        {
            throw new NotFoundException($"Student with id {idStudent} not found");
        }
        return new StudentDashboardDto 
        { 
            StudentId = student.StudentId, 
            IndexNumber = student.IndexNumber,
            FullName = student.FullName,
            IsActive = student.IsActive,
            Enrollments = student.Enrollments.Select(e => new EnrollmentDto
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrolledAt = e.EnrolledAt,
                Status = e.Status,
                Course = new CourseDashboardDto
                {
                    CourseId = e.Course.CourseId,
                    Code = e.Course.Code,
                    Name = e.Course.Name,
                    Credits = e.Course.Credits
                }
            }).ToList(),
            Submissions = student.Submissions.Select(su => new SubmissionDto
            {
                SubmissionId = su.SubmissionId,
                Assignment = new AssignmentDashboardDto
                {
                    AssignmentId = su.Assignment.AssignmentId,
                    Title = su.Assignment.Title,
                    DueDate = su.Assignment.DueDate,
                    MaxPoints = su.Assignment.MaxPoints,
                    IsPublished = su.Assignment.IsPublished,
                },
                RepositoryUrl = su.RepositoryUrl,
                Status = su.Status,
                Score = su.Score,
                Feedback = su.Feedback
            }).ToList()
        };
    }
}