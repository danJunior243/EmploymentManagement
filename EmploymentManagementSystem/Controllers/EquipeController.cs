using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmploymentManagementSystem.Controllers
{


    [Authorize]
    public class EquipeController : Controller
    {

        private readonly EquipeService _equipeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public EquipeController(EquipeService equipeService, UserManager<ApplicationUser> userManager)
        {
            _equipeService = equipeService;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {

            // L'équipe est celle de l'employé rattaché au compte connecté,
            // jamais celle d'un identifiant reçu dans l'adresse
            var user = await _userManager.GetUserAsync(User);

            if (user?.EmployeId == null)
                return View(new List<MembreEquipe>());   // compte sans employé : équipe vide

            var equipe = await _equipeService.GetEquipeAsync(user.EmployeId.Value);
            return View(equipe);
        }
    }
}
