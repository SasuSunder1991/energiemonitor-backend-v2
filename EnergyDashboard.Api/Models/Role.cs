namespace EnergyDashboard.Api.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // NICHT nullable + leere Liste als Default
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}