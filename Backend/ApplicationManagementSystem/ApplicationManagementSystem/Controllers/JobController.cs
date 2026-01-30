using ApplicationManagementSystem.Models.DTOModels;
using ApplicationManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobContract _jobService;

        public JobController(IJobContract jobService)
        {
            _jobService = jobService;
        }

        [HttpGet("jobs")]
        public async Task<IActionResult> GetAllJobs()
        {
            var jobs = await _jobService.GetAllJobs();
            return Ok(jobs);
        }

        [HttpGet("with-application-count")]
        public async Task<IActionResult> GetJobsWithApplicationCount()
        {
            var jobs = await _jobService.GetJobsWithApplicationCount();
            return Ok(jobs);
        }

        [HttpPost]
        public async Task<IActionResult> AddJob([FromBody] CreateJobDTO createJobDto)
        {
            await _jobService.AddJob(createJobDto);
            return Ok();
        }

    }
}
