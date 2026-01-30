using ApplicationManagementSystem.Models.DTOModels;

namespace ApplicationManagementSystem.Services.Interfaces
{
    public interface IJobContract
    {
        Task<IEnumerable<JobDTO>> GetAllJobs();
        Task<IEnumerable<JobWithApplicationCountDTO>> GetJobsWithApplicationCount();
        Task AddJob(CreateJobDTO createJobDto);
    }
}
