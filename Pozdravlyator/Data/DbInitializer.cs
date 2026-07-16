using Microsoft.EntityFrameworkCore;
using Pozdravlyator.Data;
using Pozdravlyator.Models;

namespace Pozdravlyator.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        if (await db.BirthdayPeople.AnyAsync())
            return;

        var today = DateTime.Today;
        var seedData = new List<BirthdayPerson>
        {
            new()
            {
                Name = "Анна Петрова",
                BirthDate = DateOnly.FromDateTime(today),
                Category = PersonCategory.Friend,
                Note = "Любит торт с вишней",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Дмитрий Козлов",
                BirthDate = DateOnly.FromDateTime(today.AddDays(3)),
                Category = PersonCategory.Colleague,
                Note = "Команда разработки",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Елена Смирнова",
                BirthDate = DateOnly.FromDateTime(today.AddDays(7)),
                Category = PersonCategory.Relative,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Игорь Волков",
                BirthDate = DateOnly.FromDateTime(today.AddDays(14)),
                Category = PersonCategory.Acquaintance,
                Note = "Познакомились на конференции",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Мария Иванова",
                BirthDate = DateOnly.FromDateTime(new DateTime(1992, today.AddDays(-12).Month, today.AddDays(-12).Day)),
                Category = PersonCategory.Friend,
                Note = "ДР уже прошёл в этом году",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Сергей Новиков",
                BirthDate = DateOnly.FromDateTime(today.AddDays(21)),
                Category = PersonCategory.Colleague,
                CreatedAt = DateTime.UtcNow
            }
        };

        db.BirthdayPeople.AddRange(seedData);
        await db.SaveChangesAsync();
    }
}
