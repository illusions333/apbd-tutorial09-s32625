using apbd09.Exceptions;
using apbd09.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd09.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentsService _studentsService;

    public StudentsController(IStudentsService studentsService)
    {
        _studentsService = studentsService;
    }
    
    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetStudentDashboard([FromRoute] int idStudent)
    {
        try
        {
            var dashboard = await _studentsService.GetStudentDashboardAsync(idStudent);
            return Ok(dashboard);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}