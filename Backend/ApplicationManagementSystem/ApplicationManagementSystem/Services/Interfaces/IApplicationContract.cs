using ApplicationManagementSystem.Models.DTOModels;

namespace ApplicationManagementSystem.Services.Interfaces
{
    public interface IApplicationContract
    {
        Task<IEnumerable<ApplicationDTO>> GetApplicationsByJobId(int jobId);
        Task<IEnumerable<ApplicationDTO>> GetApplicationsByJobIdStatus(int jobId, int statusId);
        Task UpdateApplication(int applicationId, int jobId, int statusId);

    }
}
