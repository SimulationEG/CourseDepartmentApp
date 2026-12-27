using CourseDepartmentApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseDepartmentApp.Data;

public class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses { get; set; }

    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>()
            .HasQueryFilter("SoftDelete", d => !d.IsDeleted);

        modelBuilder.Entity<Department>().HasData(SeedData.Departments);
        modelBuilder.Entity<Course>().HasData(SeedData.Courses);
    }
}
