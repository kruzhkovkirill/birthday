namespace Pozdravlyator.Models.ViewModels;

public class BirthdayListViewModel
{
    public IReadOnlyList<BirthdayCardViewModel> Items { get; set; } = [];
    public string? SortBy { get; set; }
    public string? FilterCategory { get; set; }
}
