using Microsoft.AspNetCore.Mvc;

namespace SistemaEquipe.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
