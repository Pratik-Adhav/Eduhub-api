using OnlineCourse.Core.Models;
using OnlineCourse.Data;

namespace OnlineCourse.Service;

public class CourseService(ICourseRepository courseRepository):ICourseService
{
    public Task<List<CourseModel>> GetAllCoursesAsync(int? categoryId = null)
    {
        return courseRepository.GetAllCoursesAsync(categoryId);
    }

    public Task<CourseDetailModel> GetCourseDetailAsync(int id)
    {
        return courseRepository.GetCourseDetailAsync(id);
    }
}