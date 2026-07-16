using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Pozdravlyator.Models;
using Pozdravlyator.Models.ViewModels;

namespace Pozdravlyator.Helpers;

public static class BirthdayHelper
{
    public static int DaysUntilBirthday(DateOnly birthDate, DateOnly today)
    {
        var thisYear = new DateOnly(today.Year, birthDate.Month, birthDate.Day);
        if (thisYear < today)
            thisYear = thisYear.AddYears(1);

        return thisYear.DayNumber - today.DayNumber;
    }

    public static bool IsBirthdayToday(DateOnly birthDate, DateOnly today) =>
        birthDate.Month == today.Month && birthDate.Day == today.Day;

    public static int CalculateAge(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (new DateOnly(today.Year, birthDate.Month, birthDate.Day) > today)
            age--;

        return Math.Max(age, 0);
    }

    public static int UpcomingAge(DateOnly birthDate, DateOnly today)
    {
        var daysUntil = DaysUntilBirthday(birthDate, today);
        return CalculateAge(birthDate, today) + (daysUntil == 0 ? 0 : 1);
    }

    public static string FormatDaysLabel(int daysUntil)
    {
        if (daysUntil == 0)
            return "Сегодня!";

        if (daysUntil == 1)
            return "Завтра";

        return $"Через {daysUntil} {PluralizeDays(daysUntil)}";
    }

    public static string GetCategoryLabel(PersonCategory category)
    {
        var member = typeof(PersonCategory).GetMember(category.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? category.ToString();
    }

    public static int GetDisplayAge(int personId) =>
        18 + (personId * 7 + 3) % 8;

    public static BirthdayCardViewModel ToCardViewModel(BirthdayPerson person, DateOnly today)
    {
        var daysUntil = DaysUntilBirthday(person.BirthDate, today);
        var displayAge = GetDisplayAge(person.Id);
        return new BirthdayCardViewModel
        {
            Id = person.Id,
            Name = person.Name,
            BirthDate = person.BirthDate,
            Category = person.Category,
            Note = person.Note,
            PhotoPath = person.PhotoPath,
            DaysUntil = daysUntil,
            IsToday = daysUntil == 0,
            Age = displayAge,
            UpcomingAge = displayAge,
            CategoryLabel = GetCategoryLabel(person.Category),
            DaysLabel = FormatDaysLabel(daysUntil)
        };
    }

    private static string PluralizeDays(int count)
    {
        var mod10 = count % 10;
        var mod100 = count % 100;

        if (mod100 is >= 11 and <= 14)
            return "дней";

        return mod10 switch
        {
            1 => "день",
            2 or 3 or 4 => "дня",
            _ => "дней"
        };
    }
}
