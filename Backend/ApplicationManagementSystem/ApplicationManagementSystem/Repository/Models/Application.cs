using System.Net.NetworkInformation;

namespace ApplicationManagementSystem.Repository.Models
{
    public partial class Application
    {   
        public int ApplicationId { get; set; }
        public string ApplicantName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int JobId { get; set; }
        public int StatusId { get; set; }
        public Job Job { get; set; } = null!;
        public Status Status { get; set; } = null!;
    }
}
