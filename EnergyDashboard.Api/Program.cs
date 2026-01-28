using EnergyDashboard.Api.Config;
using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + MySQL
builder.Services.AddDbContext<EnergyContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 44))
    )
);

// MQTT Config
builder.Services.Configure<MqttSettings>(
    builder.Configuration.GetSection("MQTT"));

// MQTT Background Service
builder.Services.AddHostedService<MqttBackgroundService>();

var app = builder.Build();

// Migration + Seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EnergyContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();






