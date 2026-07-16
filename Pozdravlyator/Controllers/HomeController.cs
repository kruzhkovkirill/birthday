using Microsoft.AspNetCore.Mvc;
using Pozdravlyator.Services;

namespace Pozdravlyator.Controllers;

public class HomeController(IBirthdayService birthdayService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = await birthdayService.GetHomeDataAsync();
        return View(model);
    }

    public IActionResult Error()
    {
        return View();
    }
}
