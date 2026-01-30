using ApplicationManagementSystem.Repository.Interfaces;
using ApplicationManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationManagementSystem.Repository.Implementations
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _databaseContext;
        public ApplicationRepository( ApplicationDbContext dbContext) {
            _databaseContext = dbContext;
        }

        public async Task<IEnumerable<Application>> GetByJobId(int jobId) {
            var applications = await _databaseContext.Applications
                .Include(application => application.Job)
                .Include(application => application.Status)
                .Where(application => application.JobId == jobId)
                .ToListAsync();
            return applications;
        }

        public async Task<IEnumerable<Application>> GetByJobIdStatus(int jobId, int statusId) { 
            var applications =  await _databaseContext.Applications
                .Include(application => application.Job)
                .Include(application => application.Status)
                .Where(application => application.StatusId == statusId)
                .Where(application => application.JobId == jobId)
                .ToListAsync();
            return applications;
        }

        public async Task UpdateApplication(Application application)
        {
            _databaseContext.Applications.Update(application);
            await _databaseContext.SaveChangesAsync();
        }
        public async Task<Application?> GetById(int applicationId)
        {
            return await _databaseContext.Applications
                .FirstOrDefaultAsync(application => application.ApplicationId == applicationId);
        }

    }
}
