using GymManagementMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class AdminController(DemoDataService demoDataService) : Controller
{
    public IActionResult Dashboard(string? keyword)
    {
        ViewBag.CurrentRole = "Admin";
        var vm = demoDataService.GetAdminDashboard();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            vm.Members = demoDataService.GetMembers(keyword);
            ViewBag.Keyword = keyword;
        }
        return View(vm);
    }
}
