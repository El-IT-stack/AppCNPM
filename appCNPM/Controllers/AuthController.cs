using GymManagementMvc.Models;
using GymManagementMvc.Services;
using GymManagementMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMvc.Controllers;

public class AuthController(DemoDataService demoDataService) : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["Toast"] = $"Đăng nhập thành công với vai trò {model.Role}.";

        return model.Role switch
        {
            UserRole.Member => RedirectToAction("Dashboard", "Member"),
            UserRole.Receptionist => RedirectToAction("Dashboard", "Receptionist"),
            UserRole.Trainer => RedirectToAction("Dashboard", "Trainer"),
            UserRole.Admin => RedirectToAction("Dashboard", "Admin"),
            _ => RedirectToAction("Index", "Home")
        };
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        demoDataService.AddMember(model.FullName, model.Phone, model.MembershipPlan);
        TempData["Toast"] = "Đăng ký hội viên thành công.";
        return RedirectToAction(nameof(Login));
    }
}
