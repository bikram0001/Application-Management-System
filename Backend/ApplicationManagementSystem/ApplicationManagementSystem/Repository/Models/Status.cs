namespace ApplicationManagementSystem.Repository.Models
{
    public partial class Status
    {
        public int StatusId { get; set; }        
        public string StatusName { get; set; } = null!;

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
