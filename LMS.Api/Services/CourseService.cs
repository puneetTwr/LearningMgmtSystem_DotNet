namespace LMS.Api.Services;

using LMS.Api.Database;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

public class CourseService(ApplicationDbContext db)
{
    public async Task<List<Course>> GetCourses(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return await db.Courses.ToListAsync();

        return await db.Courses.Where(c => c.Title.Contains(search)).ToListAsync();
    }

    public async Task<Course?> GetCourseById(int id)
    {
        return await db.Courses.FindAsync(id);
    }

    public async Task<Course> CreateCourse(CreateCourseRequest request)
    {
        var course = new Course(0, request.Title, request.Instructor);
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return course;
    }

    public async Task<List<Course>> CreateCourses(List<CreateCourseRequest> requests)
    {
        var courses = requests.Select(r => new Course(0, r.Title, r.Instructor)).ToList();
        db.Courses.AddRange(courses);
        await db.SaveChangesAsync();
        return courses;
    }

    public async Task<Course?> UpdateCourse(int id, CreateCourseRequest request)
    {
        var rows = await db
            .Courses.Where(c => c.Id == id)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(c => c.Title, request.Title)
                    .SetProperty(c => c.Instructor, request.Instructor)
            );

        if (rows == 0)
            return null;

        return await db.Courses.FindAsync(id);
    }

    public async Task<bool> DeleteCourse(int id)
    {
        var rows = await db.Courses.Where(c => c.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }
}
