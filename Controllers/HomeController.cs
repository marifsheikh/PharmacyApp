using Microsoft.AspNetCore.Mvc;

namespace PharmacyApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (!HttpContext.Session.GetInt32("UserId").HasValue)
            return RedirectToAction("Login", "Account");
        return View();
    }
}
