namespace EnergyDashboard.Api.Models
{
    public class EnergyMessage
    {
        public string DeviceId { get; set; } = string.Empty;
        public double Value { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
