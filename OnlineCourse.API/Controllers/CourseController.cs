using Microsoft.AspNetCore.Mvc;
using OnlineCourse.Core.Models;
using OnlineCourse.Service;

namespace OnlineCourse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(ICourseService courseService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<CourseModel>>> GetAllCoursesAsync()
        {
            var courses = await courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("Category/{categoryId}")]
        public async Task<ActionResult<CourseDetailModel>> GetAllCoursesByIdAsync([FromRoute] int categoryId)
        {
            var courses = await  courseService.GetAllCoursesAsync(categoryId);
            return Ok(courses);
        }
        
        [HttpGet("Detail/{courseId}")]
        public async Task<ActionResult<CourseDetailModel>> GetCourseDetailAsync([FromRoute] int courseId)
        {
            var courseDetails = await  courseService.GetCourseDetailAsync(courseId);
            if (courseDetails == null)
            {
                return NotFound(); //NotFound means it returns status code 404
            }
            return Ok(courseDetails);
        }
    }
}
