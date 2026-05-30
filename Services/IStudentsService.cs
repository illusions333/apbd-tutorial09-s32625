using apbd09.DTOs;

namespace apbd09.Services;

public interface IStudentsService 
{
    Task<StudentDashboardDto> GetStudentDashboardAsync(int idStudent);
}