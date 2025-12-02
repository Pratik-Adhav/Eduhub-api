using OnlineCourse.Core.Models;

namespace OnlineCourse.Service;
//Service is meant for writing business logic
//This is the place we write business logic. As our application is small we might not need business logic.
public interface ICourseCategoryService
{
    Task<CourseCategoryModel?> GetByIdAsync(int id);
    Task<List<CourseCategoryModel>> GetCategoriesAsync();
}