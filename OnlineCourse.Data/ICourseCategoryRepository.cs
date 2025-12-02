using OnlineCourse.Core.Entities;

namespace OnlineCourse.Data;

public interface ICourseCategoryRepository
{
    /* These methods are synchronous
    CourseCategory? GetById(int id);
    List<CourseCategory> GetCategories();
    */
    
    //These methods are asynchronous. Async methods always return task.
    Task<CourseCategory> GetByIdAsync(int id);
    Task<List<CourseCategory>> GetCategoriesAsync();
}