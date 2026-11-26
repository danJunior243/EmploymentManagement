using EmploymentManagement.BLL;
using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using EmploymentManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EmploymentManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly DashboardService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ILogger<HomeController> logger, DashboardService dashboardService, UserManager<ApplicationUser> userManager )
        {
            _logger = logger;
            _dashboardService = dashboardService;
            _userManager = userManager;
        }

        [Authorize]
        public async Task< IActionResult> Index()
        {
            if(User.IsInRole("Admin"))
            {
                return View("IndexAdmin", await _dashboardService.GetDashboardAdminAsync());
            }

            var user = await _userManager.GetUserAsync(User); // le compte connecté
            int? employeId = user?.EmployeId;   // l'Id de sa fiche, ou null

            if (employeId == null)
                return View("SansEmploye");

            return View("IndexEmploye", await _dashboardService.GetDashboardEmployeAsync(employeId.Value));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
