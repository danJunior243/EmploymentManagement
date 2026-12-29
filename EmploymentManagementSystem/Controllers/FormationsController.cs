using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using EmploymentManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace EmploymentManagementSystem.Controllers
{
    [Authorize]
    public class FormationsController : Controller
    {
        private readonly FormationService _formationService;
        private readonly UserManager<ApplicationUser> _userManager;
        public FormationsController(FormationService formationService, UserManager<ApplicationUser> userManager)
        {
            _formationService = formationService;
            _userManager = userManager;
        }
        private async Task<int?> GetMonEmployeIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.EmployeId;
        }
        public async Task<IActionResult> Index()
        {
            /*
             on recupere l'utilisateur connecté et on vérifie s'il est admin ou non. Si l'utilisateur est admin, on affiche toutes les formations, sinon on affiche 
            seulement les formations actives. 
            On récupère également l'identifiant de l'employé connecté pour savoir s'il peut s'inscrire à une formation.
             
             */
            var monId = await GetMonEmployeIdAsync();
            bool estAdmin = User.IsInRole("Admin");
            


            var vm = new FormationsIndexViewModel
            {
                Formations = await _formationService.GetFormationsAsync(seulementActives:!estAdmin),
                PeutSinscrire = monId != null
            };

            if (monId != null)
            {
                var inscriptions = await _formationService.GetInscriptionsEmployeAsync(monId.Value);
                vm.FormationsInscrites = inscriptions.Select(i => i.FormationId).ToList();
            }
            return View(vm);
        }
        [Authorize(Roles = "Admin")] public IActionResult Create() => View(new FormationViewModel());
        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(FormationViewModel vm)
        {

            if (!ModelState.IsValid)
            {
                return  View(vm);
            }
            var formation = new Formation
            {
               
                Titre = vm.Titre,
                Description = vm.Description,
                //Le ! après DureeHeures dit au compilateur que la valeur n’est pas null: c’est vrai ici, parce que [Required] a déjà été vérifié par ModelState.IsValid.
                DureeHeures = vm.DureeHeures!.Value,

            };

            var (succes, erreur) = await _formationService.CreateFormationAsync(formation);

            if (!succes)
            {
                ModelState.AddModelError(string.Empty, erreur!);
                return  View(vm);
            }
            TempData["Succes"] = "Training created.";
            return RedirectToAction(nameof(Index));

          
        }

        [HttpGet, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var formation = await _formationService.GetFormationByIdAsync(id);
            if (formation == null) return NotFound();

            //On initialise le view model avec les informations qui seront envoyés à la vue 
            var viewModel = new FormationViewModel
            {
                Id = formation.Id,
                Titre = formation.Titre,
                Description = formation.Description,
                DureeHeures = formation.DureeHeures
            };
              return View(viewModel);
        
        
        
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, FormationViewModel vm)
        {
            vm.Id = id;

            if (!ModelState.IsValid)
            {

                return View(vm);
            }

            //On initialise le view model avec les informations qui seront envoyés à la vue 

            var formation = new Formation
            {
                Id = id,
                Titre = vm.Titre,
                Description = vm.Description,
                DureeHeures = vm.DureeHeures!.Value
            };


            var (succes, erreur) = await _formationService.UpdateFormationAsync(formation);
            if (!succes)
            {
                ModelState.AddModelError(string.Empty, erreur!);
                return View(vm);
            }
            TempData["Succes"] = "Training updated.";
            return RedirectToAction(nameof(Index));


        }

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActif(int id)
        {
            var (succes, erreur) = await _formationService.ChangerActifAsync(id);
            if (!succes)
            {
                TempData["Erreur"] = erreur;
            }
            else
            {
                TempData["Succes"] = "Training status changed.";
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Inscrire(int id)
        {
            // On récupère l'identifiant de l'employé connecté. Si c'est null, on affiche un message d'erreur et on redirige vers
            // l'index. Sinon, on appelle la méthode InscrireAsync du service FormationService pour inscrire l'employé à la formation.
            // On affiche un message de succès ou d'erreur selon le résultat et on redirige vers l'index.
            var monId = await GetMonEmployeIdAsync();
            if (monId == null)
            {
                TempData["Erreur"] = "You must be logged in as an employee to register for a training.";
                return RedirectToAction(nameof(Index));
            }
            var (succes, erreur) = await _formationService.InscrireAsync(monId.Value, id);
            if (!succes)
            {
                TempData["Erreur"] = erreur;
            }
            else
            {
                TempData["Succes"] = "You have been registered for the training.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Terminer(int id)
        {
            var monId = await GetMonEmployeIdAsync();
            if (monId == null)
            {
                TempData["Erreur"] = "You must be logged in as an employee to complete a training.";
                return RedirectToAction(nameof(MesFormations));
            }
            bool termine = await _formationService.TerminerAsync(id, monId.Value);
            if (!termine)
            {
                TempData["Erreur"] = "Failed to mark training as completed.";
            }
            else
            {
                TempData["Succes"] = "Training marked as completed.";
            }
            return RedirectToAction(nameof(MesFormations));
        }

        public async Task<IActionResult> MesFormations()
        {
            var monId = await GetMonEmployeIdAsync();

            var inscriptions = monId == null
                ? new List<InscriptionFormation>()
                : await _formationService.GetInscriptionsEmployeAsync(monId.Value);

            return View(inscriptions);
        }






        // Edit GET: charger par id, 404 si null, remplir le vm
        // Edit POST: l'Id vient de la ROUTE (jamais du formulaire), même logique que Create
        // ToggleActif POST (admin): appelle ChangerActifAsync, message, redirection
        // Inscrire POST: monId null → TempData["Erreur"]; sinon InscrireAsync(monId.Value, id)
        // MesFormations GET: monId null → liste vide; sinon GetInscriptionsEmployeAsync
        // Terminer POST: TerminerAsync(id, monId), message selon le résultat

    }
}
