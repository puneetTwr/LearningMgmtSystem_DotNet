using LMS.Api.Models;
using LMS.Api.Services;

namespace LMS.Api.Endpoints;

public static class CourseEndpoints
{
    public static void MapCourseEndpoints(this WebApplication app)
    {
        app.MapGet(
            "/courses",
            (string? search, CourseService courseService) =>
            {
                return courseService.GetCourses(search);
            }
        );

        app.MapPost(
            "/courses",
            (CreateCourseRequest request, CourseService courseService) =>
            {
                var newCourse = courseService.CreateCourse(request);
                return Results.Created($"/courses/{newCourse.Id}", newCourse);
            }
        );

        app.MapGet(
            "/courses/{id}",
            (int id, CourseService courseService) =>
            {
                var course = courseService.GetCourseById(id);
                if (course is null)
                {
                    return Results.NotFound(new { Message = "Course not found" });
                }
                return Results.Ok(course);
            }
        );

        app.MapPut(
            "/courses/{id}",
            (int id, CreateCourseRequest request, CourseService courseService) =>
            {
                var updatedCourse = courseService.UpdateCourse(id, request);

                if (updatedCourse is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(updatedCourse);
            }
        );

        app.MapDelete(
            "/courses/{id}",
            (int id, CourseService courseService) =>
            {
                var deleted = courseService.DeleteCourse(id);

                if (!deleted)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            }
        );
    }
}
