using EnergyDashboard.Api.Models;

namespace EnergyDashboard.Api.Data
{
    public static class DbSeeder
    {
        public static void Seed(EnergyContext context)
        {
            // Wenn schon Daten existieren -> nichts tun
            if (context.Buildings.Any())
                return;

            // ----------------------------------------------------
            // 1. Buildings
            // ----------------------------------------------------
            var buildingA = new Building { Name = "Gebäude A" };
            var buildingB = new Building { Name = "Gebäude B" };
            var buildingC = new Building { Name = "Gebäude C" };

            context.Buildings.AddRange(buildingA, buildingB, buildingC);
            context.SaveChanges();

            // ----------------------------------------------------
            // 2. Floors
            // ----------------------------------------------------
            var floorA1 = new Floor { Name = "EG", BuildingId = buildingA.Id };
            var floorA2 = new Floor { Name = "1. OG", BuildingId = buildingA.Id };

            var floorB1 = new Floor { Name = "EG", BuildingId = buildingB.Id };
            var floorC1 = new Floor { Name = "EG", BuildingId = buildingC.Id };

            context.Floors.AddRange(floorA1, floorA2, floorB1, floorC1);
            context.SaveChanges();

            // ----------------------------------------------------
            // 3. Rooms
            // ----------------------------------------------------
            var room101 = new Room { Name = "101", FloorId = floorA1.Id };
            var room102 = new Room { Name = "102", FloorId = floorA1.Id };
            var room201 = new Room { Name = "201", FloorId = floorA2.Id };

            context.Rooms.AddRange(room101, room102, room201);
            context.SaveChanges();

            // ----------------------------------------------------
            // 4. Devices (Displays)
            // ----------------------------------------------------
            var device1 = new Device
            {
                DeviceId = "display-101",
                Type = "Display",
                Status = "OFF",
                RoomId = room101.Id
            };

            var device2 = new Device
            {
                DeviceId = "display-102",
                Type = "Display",
                Status = "OFF",
                RoomId = room102.Id
            };

            context.Devices.AddRange(device1, device2);
            context.SaveChanges();

            // ----------------------------------------------------
            // 5. PV Systems
            // ----------------------------------------------------
            var pvA = new PVSystem { SystemId = "pv-a", Location = "Dach Gebäude A" };
            var pvB = new PVSystem { SystemId = "pv-b", Location = "Dach Gebäude B" };

            context.PVSystems.AddRange(pvA, pvB);
            context.SaveChanges();

            // ----------------------------------------------------
            // 6. Roles
            // ----------------------------------------------------
            var adminRole = new Role { Name = "Admin" };
            var hmRole = new Role { Name = "Hausmeister" };

            context.Roles.AddRange(adminRole, hmRole);
            context.SaveChanges();

            // ----------------------------------------------------
            // 7. Users
            // (ACHTUNG: Passwörter sind hier nur Beispiele!)
            // ----------------------------------------------------
            var userAdmin = new User
            {
                Email = "admin@bbs-technik.de",
                PasswordHash = "1234",
                RoleId = adminRole.Id
            };

            var userHM = new User
            {
                Email = "hm@bbs-technik.de",
                PasswordHash = "1234",
                RoleId = hmRole.Id
            };

            context.Users.AddRange(userAdmin, userHM);
            context.SaveChanges();
        }
    }
}
