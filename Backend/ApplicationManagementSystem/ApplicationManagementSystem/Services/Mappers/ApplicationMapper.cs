using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Repository.Models;

namespace ApplicationManagementSystem.Services.Mappers
{
    public class ApplicationMapper
    {
        public static ApplicationDTO MapToApplicationDTO(Application application) 
        {
            return new ApplicationDTO
            {
                ApplicationId = application.ApplicationId,
                ApplicantName = application.ApplicantName,
                Email = application.Email,
                JobId = application.JobId,
                JobTitle = application.Job.Title,
                StatusId = application.StatusId,
                StatusName = application.Status.StatusName
            };
        }
        public static Application MapToApplication(ApplicationDTO dto)
        {
            return new Application
            {
                ApplicationId = dto.ApplicationId,
                ApplicantName = dto.ApplicantName,
                Email = dto.Email,
                JobId = dto.JobId,
                StatusId = dto.StatusId
            };
        }
    }
}
