using apbd09.Exceptions;
using apbd09.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd09.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICoursesService _coursesService;

    public CoursesController(ICoursesService coursesService)
    {
        _coursesService = coursesService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = false)
    {
        var courses = await _coursesService.GetCoursesAsync(activeOnly);
        return Ok(courses);
    }
    
    [HttpGet("{idCourse}/assignments")]
    public async Task<IActionResult> GetAssignmentsForCourse(int idCourse, [FromQuery] bool publishedOnly = false)
    {
        try
        {
            var assignments = await _coursesService.GetAssignmentsForCourseAsync(idCourse, publishedOnly);
            return Ok(assignments);
        } catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}