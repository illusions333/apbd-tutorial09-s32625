using apbd09.Data;
using apbd09.DTOs;
using apbd09.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd09.Services;

public class CoursesService : ICoursesService
{
    private readonly UniversityTasksDbContext _context;
    public CoursesService(UniversityTasksDbContext context)
    {
        _context = context;
    }
    public async Task<List<CourseDto>> GetCoursesAsync(bool activeOnly)
    {
        var course = _context.Courses
            .AsNoTracking();
        if (activeOnly)
        {
            course = course.Where(c => c.IsActive);
        }
        return await course.Select(c => new CourseDto
        {
            CourseId = c.CourseId,
            Code = c.Code,
            Name = c.Name,
            Credits = c.Credits,
            AssignmentsCount = c.Assignments.Count
        }).ToListAsync();
    }

    public async Task<List<AssignmentDto>> GetAssignmentsForCourseAsync(int idCourse, bool publishedOnly)
    {
        var course = await _context.Courses.AsNoTracking()
            .Include(c => c.Assignments)
            .ThenInclude(a => a.Submissions)
            .FirstOrDefaultAsync(c => c.CourseId == idCourse);
        if (course == null)
        {
            throw new NotFoundException($"Course with id {idCourse} not found");
        }

        var assignments = course.Assignments;
        if (publishedOnly)
        {
            assignments = assignments.Where(a => a.IsPublished).ToList();
        }
        return assignments.Select(a => new AssignmentDto
        {
            AssignmentId = a.AssignmentId,
            Title = a.Title,
            DueDate = a.DueDate,
            MaxPoints = a.MaxPoints,
            IsPublished = a.IsPublished,
            SubmissionsCount = a.Submissions.Count
        }).ToList();
    }

}