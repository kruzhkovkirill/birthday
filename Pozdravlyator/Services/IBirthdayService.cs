using Pozdravlyator.Models;
using Pozdravlyator.Models.ViewModels;

namespace Pozdravlyator.Services;

public interface IBirthdayService
{
    Task<HomeIndexViewModel> GetHomeDataAsync(int upcomingDays = 30);
    Task<BirthdayListViewModel> GetAllAsync(string? sortBy = null, string? filterCategory = null);
    Task<BirthdayPerson?> GetByIdAsync(int id);
    Task<BirthdayCardViewModel?> GetCardByIdAsync(int id);
    Task<BirthdayPerson> CreateAsync(BirthdayFormViewModel model, string? photoPath);
    Task<bool> UpdateAsync(int id, BirthdayFormViewModel model, string? photoPath, bool removePhoto);
    Task<bool> DeleteAsync(int id);
}
