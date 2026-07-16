using Microsoft.EntityFrameworkCore;
using Pozdravlyator.Data;
using Pozdravlyator.Helpers;
using Pozdravlyator.Models;
using Pozdravlyator.Models.ViewModels;

namespace Pozdravlyator.Services;

public class BirthdayService(AppDbContext db) : IBirthdayService
{
    public async Task<HomeIndexViewModel> GetHomeDataAsync(int upcomingDays = 30)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var people = await db.BirthdayPeople.AsNoTracking().ToListAsync();

        var cards = people
            .Select(p => BirthdayHelper.ToCardViewModel(p, today))
            .ToList();

        var todayBirthdays = cards
            .Where(c => c.IsToday)
            .OrderBy(c => c.Name)
            .ToList();

        var upcomingBirthdays = cards
            .Where(c => c.DaysUntil > 0 && c.DaysUntil <= upcomingDays)
            .OrderBy(c => c.DaysUntil)
            .ThenBy(c => c.Name)
            .ToList();

        return new HomeIndexViewModel
        {
            TodayBirthdays = todayBirthdays,
            UpcomingBirthdays = upcomingBirthdays,
            TotalCount = people.Count,
            UpcomingDaysWindow = upcomingDays
        };
    }

    public async Task<BirthdayListViewModel> GetAllAsync(string? sortBy = null, string? filterCategory = null)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var query = db.BirthdayPeople.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(filterCategory) &&
            Enum.TryParse<PersonCategory>(filterCategory, out var category))
        {
            query = query.Where(p => p.Category == category);
        }

        var people = await query.ToListAsync();
        var cards = people.Select(p => BirthdayHelper.ToCardViewModel(p, today)).ToList();

        cards = sortBy switch
        {
            "name" => cards.OrderBy(c => c.Name).ToList(),
            "date" => cards.OrderBy(c => c.BirthDate.Month).ThenBy(c => c.BirthDate.Day).ToList(),
            "category" => cards.OrderBy(c => c.Category).ThenBy(c => c.DaysUntil).ToList(),
            _ => cards.OrderBy(c => c.DaysUntil).ThenBy(c => c.Name).ToList()
        };

        return new BirthdayListViewModel
        {
            Items = cards,
            SortBy = sortBy ?? "upcoming",
            FilterCategory = filterCategory
        };
    }

    public Task<BirthdayPerson?> GetByIdAsync(int id) =>
        db.BirthdayPeople.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<BirthdayCardViewModel?> GetCardByIdAsync(int id)
    {
        var person = await GetByIdAsync(id);
        if (person is null)
            return null;

        return BirthdayHelper.ToCardViewModel(person, DateOnly.FromDateTime(DateTime.Today));
    }

    public async Task<BirthdayPerson> CreateAsync(BirthdayFormViewModel model, string? photoPath)
    {
        var person = new BirthdayPerson
        {
            Name = model.Name.Trim(),
            BirthDate = model.BirthDate,
            Category = model.Category,
            Note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim(),
            PhotoPath = photoPath,
            CreatedAt = DateTime.UtcNow
        };

        db.BirthdayPeople.Add(person);
        await db.SaveChangesAsync();
        return person;
    }

    public async Task<bool> UpdateAsync(int id, BirthdayFormViewModel model, string? photoPath, bool removePhoto)
    {
        var person = await db.BirthdayPeople.FindAsync(id);
        if (person is null)
            return false;

        person.Name = model.Name.Trim();
        person.BirthDate = model.BirthDate;
        person.Category = model.Category;
        person.Note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim();

        if (removePhoto)
            person.PhotoPath = null;
        else if (!string.IsNullOrEmpty(photoPath))
            person.PhotoPath = photoPath;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var person = await db.BirthdayPeople.FindAsync(id);
        if (person is null)
            return false;

        db.BirthdayPeople.Remove(person);
        await db.SaveChangesAsync();
        return true;
    }
}
