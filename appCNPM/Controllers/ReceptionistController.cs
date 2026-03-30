using GymManagementMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class ReceptionistController(DemoDataService demoDataService) : Controller
{
    public IActionResult Dashboard(string? keyword)
    {
        ViewBag.CurrentRole = "Receptionist";
        var vm = demoDataService.GetReceptionistDashboard();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            vm.RecentMembers = demoDataService.GetMembers(keyword).Take(10).ToList();
            ViewBag.Keyword = keyword;
        }
        return View(vm);
    }
}
