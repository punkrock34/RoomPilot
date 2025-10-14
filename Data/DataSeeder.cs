using RoomPilot.Models;

namespace RoomPilot.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User { Name = "Alice Johnson", Email = "alice@example.com" },

                new User { Name = "Bob Smith", Email = "bob@example.com" },

                new User { Name = "Charlie Brown", Email = "charlie@example.com" }
            );
        }

        if (!context.Rooms.Any())
        {
            context.Rooms.AddRange(
                new Room { Name = "Conference Room A", Capacity = 10 },

                new Room { Name = "Meeting Room B", Capacity = 5 },

                new Room { Name = "Event Hall", Capacity = 50 }
            );
        }

        if (!context.Bookings.Any())
        {
            var users = context.Users.ToList();
            var rooms = context.Rooms.ToList();

            context.Bookings.AddRange(
                new Booking
                {
                    UserId = users[0].Id,
                    RoomId = rooms[0].Id,
                    StartDate = DateTime.Now.AddDays(1).AddHours(9),
                    EndDate = DateTime.Now.AddDays(1).AddHours(11)
                },
                new Booking
                {
                    UserId = users[1].Id,
                    RoomId = rooms[1].Id,
                    StartDate = DateTime.Now.AddDays(2).AddHours(14),
                    EndDate = DateTime.Now.AddDays(2).AddHours(15)
                },
                new Booking
                {
                    UserId = users[2].Id,
                    RoomId = rooms[2].Id,
                    StartDate = DateTime.Now.AddDays(3).AddHours(18),
                    EndDate = DateTime.Now.AddDays(3).AddHours(21)
                }
            );
        }

        context.SaveChanges();
    }
}
