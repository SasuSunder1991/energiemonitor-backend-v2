using System.Text.Json.Serialization;

namespace EnergyDashboard.Api.Models
{
    public class Floor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int BuildingId { get; set; }


        [JsonIgnore] // DAS IST DER FIX
        public Building? Building { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}