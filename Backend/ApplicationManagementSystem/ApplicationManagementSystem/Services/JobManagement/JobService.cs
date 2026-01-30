using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Interfaces;
using ApplicationManagementSystem.Services.Interfaces;
using ApplicationManagementSystem.Services.Mappers;

namespace ApplicationManagementSystem.Services.JobManagement
{
    public class JobService : IJobContract
    {
        private readonly IJobRepository _jobRepository;

        public JobService(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task<IEnumerable<JobDTO>> GetAllJobs()
        {
            var jobs = await _jobRepository.GetAllJobs();
            return jobs.Select(JobMapper.MapToJobDTO);
        }

        public async Task<IEnumerable<JobWithApplicationCountDTO>> GetJobsWithApplicationCount()
        {
            var jobs = await _jobRepository.GetAllJobs();
            return jobs.Select(JobMapper.MapToJobWithCountDTO);
        }

        public async Task AddJob(CreateJobDTO createJobDto)
        {
            var jobEntity = JobMapper.MapToEntity(createJobDto);
            await _jobRepository.AddJob(jobEntity);
        }
    }
}
