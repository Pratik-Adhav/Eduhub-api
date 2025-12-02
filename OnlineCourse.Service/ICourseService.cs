using OnlineCourse.Core.Models;

namespace OnlineCourse.Service;

public interface ICourseService
{
    Task<List<CourseModel>> GetAllCoursesAsync(int? categoryId = null);
    Task<CourseDetailModel> GetCourseDetailAsync(int id);
}