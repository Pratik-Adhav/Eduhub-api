using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineCourse.Service;

namespace OnlineCourse.API.Controllers
{
    //This means prefix : api/CourseCategory/actionMethod 
    //It will be controllerName without Controller word
    [Route("api/[controller]")]
    [ApiController]
    public class CourseCategoryController(ICourseCategoryService courseCategoryService) : ControllerBase
    {

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var category = await courseCategoryService.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(); //NotFound means it returns status code 404
            }
            return Ok(category); //Ok means it returns status code 200
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await courseCategoryService.GetCategoriesAsync();
            return Ok(categories); //It may return 0 categories / null result so we have not validated null result here.
        }
    }
}
