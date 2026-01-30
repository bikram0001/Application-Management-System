using System.ComponentModel.DataAnnotations;

namespace ApplicationManagementSystem.Models.DTOModels
{
    public class JobWithApplicationCountDTO
    {
        public int JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Experience { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public int ApplicationCount { get; set; }
    }
}
