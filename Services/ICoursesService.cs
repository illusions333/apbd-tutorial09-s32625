using apbd09.DTOs;

namespace apbd09.Services;

public interface ICoursesService
{
    Task<List<CourseDto>> GetCoursesAsync(bool activeOnly);
    Task<List<AssignmentDto>> GetAssignmentsForCourseAsync(int idCourse, bool publishedOnly);
}