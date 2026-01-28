using EnergyDashboard.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EnergyDashboard.Api.Data
{
    public class EnergyContextFactory : IDesignTimeDbContextFactory<EnergyContext>
    {
        public EnergyContext CreateDbContext(string[] args)
        {
            // appsettings.json laden
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<EnergyContext>();
            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );

            return new EnergyContext(optionsBuilder.Options);
        }
    }
}
