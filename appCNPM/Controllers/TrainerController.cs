using GymManagementMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class TrainerController(DemoDataService demoDataService) : Controller
{
    public IActionResult Dashboard()
    {
        ViewBag.CurrentRole = "Trainer";
        return View(demoDataService.GetTrainerDashboard());
    }
}
