namespace EnergyDashboard.Api.Config
{
    public class MqttSettings
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 1883;
        public string Topic { get; set; } = "energy/test";
    }
}













//namespace EnergyDashboard.Api.Config
//{
//    public class MqttSettings
//    {
//        public string BrokerHost { get; set; } = "localhost";
//        public int BrokerPort { get; set; } = 1883;
//        public string ClientId { get; set; } = "EnergyDashboardApi";
//        public string? Username { get; set; }
//        public string? Password { get; set; }
//        public List<string> Topics { get; set; } = new();
//    }
//}
