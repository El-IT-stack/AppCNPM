using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
