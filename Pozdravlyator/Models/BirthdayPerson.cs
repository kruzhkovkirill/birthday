using System.ComponentModel.DataAnnotations;

namespace Pozdravlyator.Models;

public class BirthdayPerson
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя — от 2 до 100 символов")]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите дату рождения")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата рождения")]
    public DateOnly BirthDate { get; set; }

    [Display(Name = "Категория")]
    public PersonCategory Category { get; set; } = PersonCategory.Friend;

    [StringLength(500)]
    [Display(Name = "Заметка")]
    public string? Note { get; set; }

    [Display(Name = "Фото")]
    public string? PhotoPath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum PersonCategory
{
    [Display(Name = "Друг")]
    Friend,

    [Display(Name = "Коллега")]
    Colleague,

    [Display(Name = "Родственник")]
    Relative,

    [Display(Name = "Знакомый")]
    Acquaintance
}
