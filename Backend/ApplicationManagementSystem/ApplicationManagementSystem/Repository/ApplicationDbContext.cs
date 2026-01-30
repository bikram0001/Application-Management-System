using ApplicationManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationManagementSystem.Repository
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
        public DbSet<Job> Jobs { get; set; } = null!;
        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<Status> Statuses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Status>().HasData(
                new Status { StatusId = 1, StatusName = "Selected" },
                new Status { StatusId = 2, StatusName = "UnderReview" },
                new Status { StatusId = 3, StatusName = "Rejected" }
            );
        }
    }

}
