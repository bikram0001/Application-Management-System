using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Models;

namespace ApplicationManagementSystem.Services.Mappers
{
    public class JobMapper
    {
        public static JobDTO MapToJobDTO(Job job)
        {
            return new JobDTO
            {
                JobId = job.JobId,
                Title = job.Title,
                Description = job.Description,
                Department = job.Department,
                Location = job.Location,
                IsActive = job.IsActive,
                Experience = job.Experience,
                Skills = job.Skills
            };
        }

        public static JobWithApplicationCountDTO MapToJobWithCountDTO(Job job)
        {
            return new JobWithApplicationCountDTO
            {
                JobId = job.JobId,
                Title = job.Title,
                Description = job.Description,
                Department = job.Department,
                Location = job.Location,
                IsActive = job.IsActive,
                Experience = job.Experience,
                Skills = job.Skills,
                ApplicationCount = job.Applications.Count
            };
        }

        public static Job MapToEntity(CreateJobDTO dto)
        {
            return new Job
            {
                Title = dto.Title,
                Description = dto.Description,
                Department = dto.Department,
                Location = dto.Location,
                IsActive = dto.IsActive,
                Experience = dto.Experience,
                Skills = dto.Skills
            };
        }
    }
}
