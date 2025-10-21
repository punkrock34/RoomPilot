using System.Security.Cryptography;
using System.Text;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Infrastructure.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User
                {
                    Name = "Popus Razvan",
                    Email = "razvan@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = "Admin"
                },
                new User
                {
                    Name = "Jane Doe",
                    Email = "jane@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = "User"
                },
                new User
                {
                    Name = "Charlie Brown",
                    Email = "charlie@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = "User"
                }
            );

            context.SaveChanges();
        }

        if (!context.Rooms.Any())
        {
            context.Rooms.AddRange(
                new Room { Name = "Conference Room A", Capacity = 10 },

                new Room { Name = "Meeting Room B", Capacity = 5 },

                new Room { Name = "Event Hall", Capacity = 50 }
            );

            context.SaveChanges();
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
            
            context.SaveChanges();
        }
    }

    private static string HashPassword(string password)
    {
        return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }

}
