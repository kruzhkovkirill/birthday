using System.ComponentModel.DataAnnotations;

namespace Pozdravlyator.Models.ViewModels;

public class BirthdayFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя — от 2 до 100 символов")]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите дату рождения")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата рождения")]
    public DateOnly BirthDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-25));

    [Display(Name = "Категория")]
    public PersonCategory Category { get; set; } = PersonCategory.Friend;

    [StringLength(500)]
    [Display(Name = "Заметка")]
    public string? Note { get; set; }

    [Display(Name = "Фотография")]
    public IFormFile? Photo { get; set; }

    public string? CurrentPhotoPath { get; set; }
    public bool RemovePhoto { get; set; }
}
