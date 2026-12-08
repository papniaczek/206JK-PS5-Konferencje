using Konferencje.Domain.Entities;
using Konferencje.Domain.Enums;
using Konferencje.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace Konferencje.Infrastructure.Persistence.Seeders;

public static class DbSeeder
{
    public static void Seed(AppDbContext context, string password)
    {
        var passwordHasher = new PasswordHasher<User>();

        var users = new List<User>
        {
            new User
            {
                FirstName = "Adam",
                LastName = "Administrator",
                Email = "admin@example.com",
                Role = UserRole.Admin
            },
            new User
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                Email = "organizer@example.com",
                Role = UserRole.Organizer
            },
            new User
            {
                FirstName = "Anna",
                LastName = "Nowak",
                Email = "speaker@example.com",
                Role = UserRole.Speaker
            },
            new User
            {
                FirstName = "Piotr",
                LastName = "Wiśniewski",
                Email = "participant@example.com",
                Role = UserRole.Participant
            }
        };

        foreach (var user in users)
        {
            if (context.Users.Any(u => u.Email == user.Email))
                continue;

            user.PasswordHash = passwordHasher.HashPassword(
                user, password);

            user.CreatedAt = DateTime.UtcNow;

            context.Users.Add(user);
        }

        context.SaveChanges();

        SeedParticipantProfiles(context);
    }
    
    private static void SeedParticipantProfiles(AppDbContext context)
    {
        var user = context.Users.FirstOrDefault(
            u => u.Email == "participant@example.com");

        if (user == null)
            return;

        if (context.ParticipantProfiles.Any(p => p.UserId == user.Id))
            return;

        var profile = new ParticipantProfile
        {
            UserId = user.Id,
            Company = "Tech Solutions",
            JobTitle = "Software Developer",
            Industry = "IT",
            Bio = "Programista aplikacji webowych.",
            Topics = ".NET, AI, Web Development",
            Offers = "Tworzenie aplikacji webowych",
            Seeking = "Partnerzy biznesowi",
            IsVisible = true,
            AcceptsMeetings = true,
            CreatedAt = DateTime.UtcNow
        };

        context.ParticipantProfiles.Add(profile);
        context.SaveChanges();
    }
}