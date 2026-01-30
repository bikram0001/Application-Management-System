using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Models;

namespace ApplicationManagementSystem.Repository.Interfaces
{
    public interface IApplicationRepository
    {
        Task<IEnumerable<Application>> GetByJobId(int jobId);
        Task<IEnumerable<Application>> GetByJobIdStatus(int jobId, int statusId);
        Task UpdateApplication(Application application);
        Task<Application?> GetById(int applicationId);
    }
}
