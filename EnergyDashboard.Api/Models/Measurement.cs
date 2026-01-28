using System.ComponentModel.DataAnnotations;

namespace EnergyDashboard.Api.Models
{
    public class Measurement
    {
        
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public int? DeviceId { get; set; } 
        public string? DeviceIdentifier { get; set; }
        public int? PVSystemId { get; set; }
    }
}
/*
 Warum DeviceId ist string sein??

 DeviceId MUSS ein string sein

Digitale Tafeln heiﬂen:

display-101

display-102

sp‰ter evtl. pv-roof-1

?? Das sind KEINE Zahlen
 
 */