using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User-Task Relationship
            modelBuilder.Entity<User>()
                .HasMany(u => u.TaskItems)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optional: Seed initial roles
            modelBuilder.Entity<User>().HasData(
     new User
     {
         Id = 1,
         Username = "admin",
         PasswordHash = "PLACEHOLDER_HASH",
         Role = "Admin",
         CreatedOn = new DateTime(2025, 10, 7, 0, 0, 0) // static date
     }
 );

        }
    }
}
