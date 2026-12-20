using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Books");

    [AllowAnonymous]
    public IActionResult Error() => View();
}
