using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Interfaces;
using ApplicationManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationManagementSystem.Repository.Implementations
{
    public class JobRepository : IJobRepository
    {
        private readonly ApplicationDbContext _databaseContext;
        public JobRepository(ApplicationDbContext dbContext) {
             _databaseContext = dbContext;
        }
        public async Task<IEnumerable<Job>> GetAllJobs() {
            var jobs = await _databaseContext.Jobs.ToListAsync();
            return jobs;
        }
        public async Task AddJob(Job job) {
            _databaseContext.Jobs.Add(job);
            await _databaseContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<JobWithApplicationCountDTO>> GetJobsWithCount()
        {
            return await _databaseContext.Jobs
                .AsNoTracking()
                .Select(job => new JobWithApplicationCountDTO
                {
                    JobId = job.JobId,
                    Title = job.Title,
                    Description = job.Description,
                    Department = job.Department,
                    Location = job.Location,
                    IsActive = job.IsActive,
                    Experience = job.Experience,
                    Skills = job.Skills,
                    ApplicationCount = job.Applications.Count()
                })
                .ToListAsync();
        }
    }
}
