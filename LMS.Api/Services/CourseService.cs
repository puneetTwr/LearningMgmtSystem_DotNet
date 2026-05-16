namespace LMS.Api.Services;

using LMS.Api.Models;

public class CourseService
{
    private readonly List<Course> _courses =
    [
        new Course(1, "React Fundamentals", "John"),
        new Course(2, ".NET Backend Basics", "Sarah"),
    ];

    public List<Course> GetCourses(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return _courses;
        }

        return _courses
            .Where(c => c.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public Course? GetCourseById(int id)
    {
        return _courses.FirstOrDefault(c => c.Id == id);
    }

    public Course CreateCourse(CreateCourseRequest request)
    {
        var course = new Course(_courses.Count + 1, request.Title, request.Instructor);

        _courses.Add(course);

        return course;
    }

    public Course? UpdateCourse(int id, CreateCourseRequest request)
    {
        var existingCourse = _courses.FirstOrDefault(c => c.Id == id);

        if (existingCourse is null)
        {
            return null;
        }

        var updatedCourse = existingCourse with
        {
            Title = request.Title,
            Instructor = request.Instructor,
        };

        var index = _courses.IndexOf(existingCourse);

        _courses[index] = updatedCourse;

        return updatedCourse;
    }

    public bool DeleteCourse(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);

        if (course is null)
        {
            return false;
        }

        _courses.Remove(course);

        return true;
    }
}
