using Microsoft.EntityFrameworkCore;
using OnlineCourse.Core.Entities;

namespace OnlineCourse.Data;

// this is primary constructor and available from .net 8
public class CourseCategoryRepository(OnlineCourseDBContext dbContext): ICourseCategoryRepository
{
    //private OnlineCourseDBContext _dbContext = dbContext;
    //All these are sync methods
    /*public CourseCategory? GetById(int id)
    {
        //Find is sync method and it will find the record based on 
        var result = dbContext.CourseCategories.Find(id);
        return result;
    }

    public List<CourseCategory> GetCategories()
    {
        var result = dbContext.CourseCategories.ToList();
        return result;
    }
    */
    
    public Task<CourseCategory?> GetByIdAsync(int id)
    {
        //Find is sync method and it will find the record based on id
        var result = dbContext.CourseCategories.FindAsync(id).AsTask();
        //As long as we don't need data immediately we can return task itself.
        return result;
    }

    public Task<List<CourseCategory>> GetCategoriesAsync()
    {
        var result = dbContext.CourseCategories.ToListAsync();
        return result;
    }
    
}