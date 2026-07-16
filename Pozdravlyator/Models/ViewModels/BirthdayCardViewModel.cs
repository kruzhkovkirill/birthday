namespace Pozdravlyator.Models.ViewModels;

public class BirthdayCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public PersonCategory Category { get; set; }
    public string? Note { get; set; }
    public string? PhotoPath { get; set; }
    public int DaysUntil { get; set; }
    public bool IsToday { get; set; }
    public int Age { get; set; }
    public int UpcomingAge { get; set; }
    public string CategoryLabel { get; set; } = string.Empty;
    public string DaysLabel { get; set; } = string.Empty;
}
