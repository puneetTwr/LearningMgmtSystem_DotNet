using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Database;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
}
