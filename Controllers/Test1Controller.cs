using Microsoft.AspNetCore.Mvc;

namespace phone.Controllers;
public class Test1Controller : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}