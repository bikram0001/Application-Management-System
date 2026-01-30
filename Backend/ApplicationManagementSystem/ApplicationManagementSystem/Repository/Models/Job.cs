using System.ComponentModel.DataAnnotations;

namespace ApplicationManagementSystem.Repository.Models
{
    public partial class Job
    {
        public int JobId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)] 
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Location { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        [MaxLength(30)]
        public string Experience { get; set; } = string.Empty;

        [MaxLength(100)] 
        public string Skills { get; set; } = string.Empty;

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
