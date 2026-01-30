using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Interfaces;
using ApplicationManagementSystem.Repository.Models;
using ApplicationManagementSystem.Services.Interfaces;
using ApplicationManagementSystem.Services.Mappers;

namespace ApplicationManagementSystem.Services.ApplicationManagement
{
    public class ApplicationService : IApplicationContract
    {
        private readonly IApplicationRepository _applicationRepository;
        public ApplicationService(IApplicationRepository applicationRepository) {
            _applicationRepository = applicationRepository;
        }

        public async Task<IEnumerable<ApplicationDTO>> GetApplicationsByJobId(int jobId) {
            var applications = await _applicationRepository.GetByJobId(jobId);
            return applications.Select(ApplicationMapper.MapToApplicationDTO);
        }

        public async Task<IEnumerable<ApplicationDTO>> GetApplicationsByJobIdStatus(int jobId, int statusId) { 
            var applications = await _applicationRepository.GetByJobIdStatus(jobId, statusId);
            return applications.Select(ApplicationMapper.MapToApplicationDTO);
        }

        public async Task UpdateApplication(int applicationId, int jobId, int statusId) {
            var application = await _applicationRepository.GetById(applicationId);
            if (application == null || application.JobId != jobId)
                throw new Exception("Application not found or invalid jobId");
            application.StatusId = statusId;
            await _applicationRepository.UpdateApplication(application);
        }
    }
}
