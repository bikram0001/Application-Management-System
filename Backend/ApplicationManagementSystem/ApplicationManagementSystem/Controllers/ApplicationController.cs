using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationContract _applicationService;

        public ApplicationController(IApplicationContract applicationService) {
            _applicationService = applicationService;
        }

        [HttpGet("job/{jobId}")]
        public async Task<IActionResult> GetApplicationsByJobId(int jobId)
        {
            var applications = await _applicationService.GetApplicationsByJobId(jobId);
            return Ok(applications);
        }

        [HttpGet("jobId/{jobId}/status/{statusId}")]
        public async Task<IActionResult> GetApplicationsByStatus(int jobId, int statusId)
        {
            var applications = await _applicationService.GetApplicationsByJobIdStatus(jobId, statusId);
            return Ok(applications);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateApplication([FromBody] ApplicationStatusUpdateDTO appStatusUpdateDto)
        {
            await _applicationService.UpdateApplication(appStatusUpdateDto.ApplicationId,appStatusUpdateDto.JobId,appStatusUpdateDto.StatusId);
            return NoContent();
        }
    }
}
