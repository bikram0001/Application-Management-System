namespace ApplicationManagementSystem.Models.DTOModels
{
    public class CreateJobDTO
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Location { get; set; } = null!;
        public bool IsActive { get; set; }
        public string Experience { get; set; } = null!;
        public string Skills { get; set; } = null!;
    }
}
