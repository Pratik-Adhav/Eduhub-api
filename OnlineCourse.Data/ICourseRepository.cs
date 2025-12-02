using OnlineCourse.Core.Models;

namespace OnlineCourse.Data;

public interface ICourseRepository
{
    Task<List<CourseModel>> GetAllCoursesAsync(int? categoryId = null );
    Task<CourseDetailModel> GetCourseDetailAsync(int id);
}