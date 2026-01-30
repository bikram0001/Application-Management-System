namespace ApplicationManagementSystem.Models.DTOModels
{
    public class ApplicationDTO
    {
        public int ApplicationId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;

        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}
