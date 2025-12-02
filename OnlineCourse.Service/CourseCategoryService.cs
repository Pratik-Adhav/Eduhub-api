using OnlineCourse.Core.Models;
using OnlineCourse.Data;

namespace OnlineCourse.Service;

/* Traditional Way to do 
public class CourseCategoryService:ICourseCategoryService
{
    private readonly ICourseCategoryRepository _courseCategoryRepository;
    public CourseCategoryService(ICourseCategoryRepository courseCategoryRepository)
    {
        _courseCategoryRepository =  courseCategoryRepository;
    }
    public async Task<CourseCategoryModel?> GetByIdAsync(int id)
    {
        var data = await courseCategoryRepository.GetByIdAsync(id);
        return new CourseCategoryModel()
        {
            CategoryId = data.CategoryId,
            CategoryName = data.CategoryName,
            Description = data.Description
        };
    }

    public Task<List<CourseCategoryModel>> GetCategoriesAsync()
    {
        throw new NotImplementedException();
        
    }
    
}
*/
public class CourseCategoryService(ICourseCategoryRepository courseCategoryRepository):ICourseCategoryService
{
    public async Task<CourseCategoryModel?> GetByIdAsync(int id)
    {
        var data = await courseCategoryRepository.GetByIdAsync(id);
        return data == null ? null : new CourseCategoryModel()
        {
            CategoryId = data.CategoryId,
            CategoryName = data.CategoryName,
            Description = data.Description
        };
    }

    public async Task<List<CourseCategoryModel>> GetCategoriesAsync()
    {
        var data = await courseCategoryRepository.GetCategoriesAsync();
        var modelData = data.Select(c => new CourseCategoryModel()
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description
        }).ToList();
        return modelData;
    }
    
}