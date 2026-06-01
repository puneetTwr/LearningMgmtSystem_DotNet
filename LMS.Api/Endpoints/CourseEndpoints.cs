using LMS.Api.Models;
using LMS.Api.Services;

namespace LMS.Api.Endpoints;

public static class CourseEndpoints
{
    public static void MapCourseEndpoints(this WebApplication app)
    {
        app.MapGet(
            "/courses",
            async (string? search, CourseService courseService) =>
            {
                return await courseService.GetCourses(search);
            }
        );

        app.MapPost(
            "/courses",
            async (CreateCourseRequest request, CourseService courseService) =>
            {
                var newCourse = await courseService.CreateCourse(request);
                return Results.Created($"/courses/{newCourse.Id}", newCourse);
            }
        );

        app.MapPost(
            "/courses/bulk",
            async (List<CreateCourseRequest> requests, CourseService courseService) =>
            {
                var newCourses = await courseService.CreateCourses(requests);
                return Results.Created("/courses", newCourses);
            }
        );

        app.MapGet(
            "/courses/{id}",
            async (int id, CourseService courseService) =>
            {
                var course = await courseService.GetCourseById(id);
                if (course is null)
                {
                    return Results.NotFound(new { Message = "Course not found" });
                }
                return Results.Ok(course);
            }
        );

        app.MapPut(
            "/courses/{id}",
            async (int id, CreateCourseRequest request, CourseService courseService) =>
            {
                var updatedCourse = await courseService.UpdateCourse(id, request);

                if (updatedCourse is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(updatedCourse);
            }
        );

        app.MapDelete(
            "/courses/{id}",
            async (int id, CourseService courseService) =>
            {
                var deleted = await courseService.DeleteCourse(id);

                if (!deleted)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            }
        );
    }
}
