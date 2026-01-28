namespace EnergyDashboard.Api.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = "info";
        public DateTime CreatedAt { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }
    }
}
