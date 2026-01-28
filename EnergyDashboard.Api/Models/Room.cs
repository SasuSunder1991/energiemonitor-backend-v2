using System.Text.Json.Serialization;

namespace EnergyDashboard.Api.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int FloorId { get; set; }

        [JsonIgnore]
        public Floor? Floor { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();
        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}

