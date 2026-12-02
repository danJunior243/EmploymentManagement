using EmploymentManagement.BLL;
using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using EmploymentManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmploymentManagementSystem.Controllers
{
    public class PointagesController : Controller
    {

        private readonly PointageService _pointageService;
        private readonly EmployeService _employeService;
        private readonly UserManager<ApplicationUser> _userManager;
        //Constructeur pour initialiser les services
        public PointagesController(PointageService pointageService,
                              EmployeService employeService,
                              UserManager<ApplicationUser> userManager)
        {
            _pointageService = pointageService;
            _employeService = employeService;
            _userManager = userManager;
        }
        // L'employé rattaché au compte connecté (null si le compte n'a pas d'employé)
        private async Task<int?> GetEmployeIdConnecteAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.EmployeId;
        }

        public async Task< IActionResult> Index(int? employeId, DateOnly? debut, DateOnly? fin)
        {

            var estAdmin = User.IsInRole("Admin");
            if (!estAdmin)
            {
                employeId = await GetEmployeIdConnecteAsync();
                if (employeId == null) return Forbid();
            }
            var viewModel = new PointagesIndexViewModel
            {
                Pointages = await _pointageService.GetPointagesAsync(employeId, debut, fin),
                EmployeId = employeId,
                Debut = debut,
                Fin = fin,
                // La liste de filtre n'existe que pour l'admin
                EmployesDisponibles = estAdmin
                ? await _employeService.GetAllEmployesAsync()
                : null





            };



            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var estAdmin = User.IsInRole("Admin");
            var viewModel = new PointageViewModel
            {
                Date = DateOnly.FromDateTime(DateTime.Today)
            };

            
            if (User.IsInRole("Admin"))
            {
                viewModel.EmployesDisponibles = await _employeService.GetAllEmployesAsync(StatutEmploye.Actif);

            }


            return View(viewModel);
        }



        [HttpPost]
        public async Task<IActionResult> Create(PointageViewModel viewModel)
        {
            var estAdmin = User.IsInRole("Admin");

            // Un employé pointe pour lui seul : on écrase ce que dit le formulaire
            if (!estAdmin)
            {
                var monId = await GetEmployeIdConnecteAsync();
                if (monId == null) return Forbid();
                viewModel.EmployeId = monId.Value;
            }

            if (!ModelState.IsValid)
            {
                // À écrire : recharger EmployesDisponibles si Admin, puis return View(viewModel)
                await ChargerEmployesAsync(viewModel);
                return View(viewModel);
            }

            var pointage = new Pointage
            {
               
                EmployeId=viewModel.EmployeId,
                Date=viewModel.Date,
                HeureArrivee=viewModel.HeureArrivee,
                HeureDepart=viewModel.HeureDepart,
            };

            var (succes, erreur) = await _pointageService.CreatePointageAsync(pointage);

            if (!succes)
            {
                // À écrire : ModelState.AddModelError(string.Empty, erreur!),
                ModelState.AddModelError(string.Empty, erreur);
                await ChargerEmployesAsync(viewModel);
                return View(viewModel);
            }

            TempData["Success"] = "Pointage enregistré.";   // même clé que dans tes autres contrôleurs
            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerEmployesAsync(PointageViewModel viewModel)
        {
            if (User.IsInRole("Admin"))
                viewModel.EmployesDisponibles = await _employeService.GetAllEmployesAsync(StatutEmploye.Actif);
        }
    }
}
