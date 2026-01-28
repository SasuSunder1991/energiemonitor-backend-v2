using Microsoft.EntityFrameworkCore;
using EnergyDashboard.Api.Models;

namespace EnergyDashboard.Api.Data
{
    public class EnergyContext : DbContext
    {
        public EnergyContext(DbContextOptions<EnergyContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Building> Buildings => Set<Building>();
        public DbSet<Floor> Floors => Set<Floor>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<PVSystem> PVSystems => Set<PVSystem>();
        public DbSet<Measurement> Measurements => Set<Measurement>();
        public DbSet<Alert> Alerts => Set<Alert>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
















































//using EnergyDashboard.Api.Models;
//using Microsoft.EntityFrameworkCore;

//namespace EnergyDashboard.Api.Data
//{
//    public class EnergyContext : DbContext
//    {
//        public EnergyContext(DbContextOptions<EnergyContext> options) : base(options)
//        {
//        }

//        public DbSet<User> Users { get; set; }
//        public DbSet<Device> Devices { get; set; }
//        public DbSet<Measurement> Measurements { get; set; }
//        public DbSet<Notification> Notifications { get; set; }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<User>().ToTable("users");
//            modelBuilder.Entity<Device>().ToTable("devices");
//            modelBuilder.Entity<Measurement>().ToTable("measurements");
//            modelBuilder.Entity<Notification>().ToTable("notifications");

//            modelBuilder.Entity<Device>()
//                .HasMany(d => d.Measurements)
//                .WithOne(m => m.Device!)
//                .HasForeignKey(m => m.Device_Id);

//            modelBuilder.Entity<Device>()
//                .HasMany(d => d.Notifications)
//                .WithOne(n => n.Device!)
//                .HasForeignKey(n => n.Device_Id);
//        }

//    }
//}
