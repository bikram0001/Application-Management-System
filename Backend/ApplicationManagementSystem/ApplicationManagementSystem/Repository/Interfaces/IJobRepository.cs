using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Models;

namespace ApplicationManagementSystem.Repository.Interfaces
{
    public interface IJobRepository
    {
        Task<IEnumerable<Job>> GetAllJobs();
        Task AddJob(Job job);
        Task<IEnumerable<JobWithApplicationCountDTO>> GetJobsWithCount();

    }
}
