using GymManagementMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class MemberController(DemoDataService demoDataService) : Controller
{
    public IActionResult Dashboard()
    {
        ViewBag.CurrentRole = "Member";
        return View(demoDataService.GetMemberDashboard());
    }
}
