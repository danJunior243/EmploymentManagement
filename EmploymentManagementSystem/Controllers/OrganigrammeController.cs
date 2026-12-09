using EmploymentManagement.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmploymentManagementSystem.Controllers
{
    [Authorize]
    public class OrganigrammeController : Controller
    {
        private readonly EmployeService _employeService;

        public OrganigrammeController(EmployeService employeService)
        {
            _employeService = employeService;
        }

        public async Task<IActionResult> Index()
        {
            var arbre = await _employeService.GetOrganigrammeAsync();
            return View(arbre);
        }
    }
}