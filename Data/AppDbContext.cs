using Microsoft.EntityFrameworkCore;
using ProTask.Models;

namespace ProTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ProjectTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // System Design Indexing for high-performance lookups
            modelBuilder.Entity<ProjectTask>()
                .HasIndex(t => t.AssignedToUserId);
        }
    }
}