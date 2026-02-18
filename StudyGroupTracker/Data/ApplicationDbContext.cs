using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudyGroupTracker.Models;

namespace StudyGroupTracker.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // ✅ garante que o EF inclui ApplicationUser no modelo
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<AssignmentItem> Assignments => Set<AssignmentItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Course>()
        .HasMany(c => c.Assignments)
        .WithOne(a => a.Course!)
        .HasForeignKey(a => a.CourseId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
