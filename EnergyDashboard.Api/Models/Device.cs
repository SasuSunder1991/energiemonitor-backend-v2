using System.Text.Json.Serialization;

namespace EnergyDashboard.Api.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string DeviceId { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = "UNKNOWN";

        public int RoomId { get; set; }

        [JsonIgnore] // DAS IST DER FIX
        public Room? Room { get; set; }

    }
}
