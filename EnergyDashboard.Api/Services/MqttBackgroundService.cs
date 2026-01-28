using EnergyDashboard.Api.Config;
using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MQTTnet;
using Microsoft.Extensions.Logging;

using System.Text;
using System.Text.Json;


namespace EnergyDashboard.Api.Services
{
    public class MqttBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly MqttSettings _settings;
        private IMqttClient _client = null!;
        private readonly ILogger<MqttBackgroundService> _logger;


        public MqttBackgroundService(
            IServiceScopeFactory scopeFactory,
            IOptions<MqttSettings> options,
            ILogger<MqttBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _settings = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 MQTT BackgroundService gestartet");

            var mqttFactory = new MqttClientFactory();
            _client = mqttFactory.CreateMqttClient();

            _client.ApplicationMessageReceivedAsync += async e =>
            {
                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                _logger.LogInformation("📥 MQTT empfangen: {Payload}", payload);

                EnergyMessage? message;

                try
                {
                    message = JsonSerializer.Deserialize<EnergyMessage>(payload);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "❌ Ungültiges MQTT-JSON");
                    return;
                }

                if (message == null) 
                {
                    _logger.LogWarning("⚠️ MQTT-Nachricht konnte nicht deserialisiert werden");
                    return;
                }

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<EnergyContext>();

                try
                {
                    db.Measurements.Add(new Measurement
                    {
                        DeviceIdentifier = message.DeviceId,
                        Value = message.Value,
                        Unit = message.Unit,
                        Timestamp = DateTime.UtcNow
                    });

                    await db.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("✅ Measurement in DB gespeichert");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Fehler beim Speichern in DB");
                }
            };

            var mqttOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(_settings.Host, _settings.Port)
                .Build();

            await _client.ConnectAsync(mqttOptions, stoppingToken);

            await _client.SubscribeAsync(
                new MqttClientSubscribeOptionsBuilder()
                    .WithTopicFilter(_settings.Topic)
                    .Build(),
                stoppingToken
            );

            _logger.LogInformation("📡 MQTT subscribed auf Topic: {Topic}", _settings.Topic);

            // 🔴 🔴 🔴 DAS WAR DER FEHLENDE TEIL
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

    }
}
