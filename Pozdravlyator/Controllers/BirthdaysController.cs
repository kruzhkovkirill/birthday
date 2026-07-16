using Microsoft.AspNetCore.Mvc;
using Pozdravlyator.Models.ViewModels;
using Pozdravlyator.Services;

namespace Pozdravlyator.Controllers;

public class BirthdaysController(
    IBirthdayService birthdayService,
    IPhotoStorageService photoStorage) : Controller
{
    public async Task<IActionResult> Index(string? sort, string? category)
    {
        var model = await birthdayService.GetAllAsync(sort, category);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var card = await birthdayService.GetCardByIdAsync(id);
        if (card is null)
            return NotFound();

        return View(card);
    }

    public IActionResult Create() => View(new BirthdayFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BirthdayFormViewModel model)
    {
        if (model.Photo is not null && !photoStorage.IsValidPhoto(model.Photo))
            ModelState.AddModelError(nameof(model.Photo), "Допустимы JPG, PNG или WebP до 5 МБ.");

        if (!ModelState.IsValid)
            return View(model);

        string? photoPath = null;
        if (model.Photo is not null)
        {
            try
            {
                photoPath = await photoStorage.SavePhotoAsync(model.Photo);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.Photo), ex.Message);
                return View(model);
            }
        }

        var person = await birthdayService.CreateAsync(model, photoPath);
        TempData["Success"] = $"«{person.Name}» добавлен в список.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var person = await birthdayService.GetByIdAsync(id);
        if (person is null)
            return NotFound();

        var model = new BirthdayFormViewModel
        {
            Id = person.Id,
            Name = person.Name,
            BirthDate = person.BirthDate,
            Category = person.Category,
            Note = person.Note,
            CurrentPhotoPath = person.PhotoPath
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BirthdayFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (model.Photo is not null && !photoStorage.IsValidPhoto(model.Photo))
            ModelState.AddModelError(nameof(model.Photo), "Допустимы JPG, PNG или WebP до 5 МБ.");

        if (!ModelState.IsValid)
            return View(model);

        var existing = await birthdayService.GetByIdAsync(id);
        if (existing is null)
            return NotFound();

        string? newPhotoPath = null;
        if (model.Photo is not null)
        {
            try
            {
                newPhotoPath = await photoStorage.SavePhotoAsync(model.Photo);
                photoStorage.DeletePhoto(existing.PhotoPath);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.Photo), ex.Message);
                return View(model);
            }
        }
        else if (model.RemovePhoto && !string.IsNullOrEmpty(existing.PhotoPath))
        {
            photoStorage.DeletePhoto(existing.PhotoPath);
        }

        var updated = await birthdayService.UpdateAsync(id, model, newPhotoPath, model.RemovePhoto);
        if (!updated)
            return NotFound();

        TempData["Success"] = "Запись обновлена.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var card = await birthdayService.GetCardByIdAsync(id);
        if (card is null)
            return NotFound();

        return View(card);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var person = await birthdayService.GetByIdAsync(id);
        if (person is null)
            return NotFound();

        photoStorage.DeletePhoto(person.PhotoPath);
        await birthdayService.DeleteAsync(id);

        TempData["Success"] = $"«{person.Name}» удалён из списка.";
        return RedirectToAction(nameof(Index));
    }
}
