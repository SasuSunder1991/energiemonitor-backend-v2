namespace EnergyDashboard.Api.Models
{
    public class PVSystem
    {
        public int Id { get; set; }
        public string SystemId { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();
    }
}
