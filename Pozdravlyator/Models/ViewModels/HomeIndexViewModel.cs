namespace Pozdravlyator.Models.ViewModels;

public class HomeIndexViewModel
{
    public IReadOnlyList<BirthdayCardViewModel> TodayBirthdays { get; set; } = [];
    public IReadOnlyList<BirthdayCardViewModel> UpcomingBirthdays { get; set; } = [];
    public int TotalCount { get; set; }
    public int UpcomingDaysWindow { get; set; }
}
