using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using EmploymentManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace EmploymentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployesController : Controller
    {
        
        private readonly EmployeService _employeService;
        private readonly DepartementService _departementService;
        private readonly AuditService _auditService;

        //Initialisation des objets dans le constructeur 
        public EmployesController(EmployeService employeService, DepartementService departementService, AuditService auditService)
        {
            _employeService = employeService;
            _departementService = departementService;
            _auditService = auditService;
        }

        //Ici on affiche les details d'un employé
        // GET: fiche détail d'un employé

        public async Task<IActionResult> Details(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null) return NotFound();
            return View(employe);
        }

        // GET: affiche le formulaire vide
        public async Task<IActionResult> Create()
        {

            //L'employé est créé avec le statut "Actif" par défaut, mais l'utilisateur peut le changer dans le formulaire.
            var viewModel = new EmployeViewModel
            {
                StatutEmployes = StatutEmploye.Actif
            };

            await ChargerListesAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeViewModel employe)
        {
            if (!ModelState.IsValid)
            {
                await ChargerListesAsync(employe);
                return View(employe);
            }

            var empl = new Employe
            {
                NomEmployes = employe.NomEmployes,
                EmailEmployes = employe.EmailEmployes,
                Poste = employe.Poste,
                StatutEmployes = employe.StatutEmployes,
                DateEmbauche = DateTime.SpecifyKind(employe.DateEmbauche, DateTimeKind.Utc),
                Salaire = employe.Salaire,
                DepartementId = employe.DepartementId,
                SuperviseurId = employe.SuperviseurId
            };

            var (succes, erreur) = await _employeService.CreateEmployeAsync(empl);
            if (!succes)
            {
                ModelState.AddModelError(string.Empty, erreur!);
                await ChargerListesAsync(employe);
                return View(employe);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null) return NotFound();

            //On initialise le view model avec les informations qui seront envoyés à la vue 
            var viewModel = new EmployeViewModel
            {
                Id = employe.Id,
                NomEmployes = employe.NomEmployes,
                EmailEmployes = employe.EmailEmployes,
                Poste = employe.Poste,
                StatutEmployes = employe.StatutEmployes,
                DateEmbauche = DateTime.SpecifyKind(employe.DateEmbauche, DateTimeKind.Utc),
                Salaire = employe.Salaire,
                DepartementId = employe.DepartementId,
                DepartementsDisponibles = await _departementService.GetAllDepartementsAsync(),
                SuperviseurId = employe.SuperviseurId
            };
            await ChargerListesAsync(viewModel);
            return View(viewModel);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EmployeViewModel employe)
        {

            // 1. L'Id vient de l'adresse, jamais du formulaire (le formulaire pourrait être falsifié)
            employe.Id = id;

            // 2. Formulaire invalide (champ obligatoire vide, e-mail mal formé, etc.) :
            //    on recharge les listes déroulantes et on réaffiche le formulaire avec ses erreurs
            if (!ModelState.IsValid)
            {
                await ChargerListesAsync(employe);
                return View(employe);
            }

            // 3. On cherche l'employé en base. S'il n'existe pas, on répond 404 (page introuvable)

            var empl = await _employeService.GetEmployeByIdAsync(id);
            if (empl == null) return NotFound();
            // 4. On copie les valeurs du formulaire dans l'employé chargé depuis la base.
            //    La date d'embauche n'est pas copiée : elle ne se modifie pas.
            empl.NomEmployes = employe.NomEmployes;
            empl.StatutEmployes = employe.StatutEmployes;
            empl.EmailEmployes = employe.EmailEmployes;
            empl.Poste = employe.Poste;
            empl.Salaire = employe.Salaire;
            empl.DepartementId = employe.DepartementId;
            empl.SuperviseurId = employe.SuperviseurId;// sans cette ligne, le superviseur serait effacé à chaque modification


            // 5. On enregistre. Le service refuse si le superviseur est invalide
            //    (son propre chef, boucle, inactif)
            var (succes, erreur) = await _employeService.UpdateEmployeAsync(empl);
            // 6. Refus : on affiche le message du service, on recharge les listes et on réaffiche le formulaire
            if (!succes)
            {
                ModelState.AddModelError(string.Empty, erreur!);
                await ChargerListesAsync(employe);
                return View(employe);
            }

            // 7. Succès : retour à la liste (le formulaire n'est pas renvoyé si l'utilisateur recharge la page)
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Archive(int id)
        {
            var (succes, erreur) = await _employeService.ArchiveEmployeAsync(id);

            if (!succes)
                TempData["Erreur"] = erreur;
            else
            {
                await _auditService.EnregistrerAsync(
                    User.FindFirstValue(ClaimTypes.NameIdentifier),
                    User.Identity?.Name ?? "unknown",
                    ActionAudit.EmployeArchive,
                    "Employe",
                    id,
                    "Employee Archived");
                TempData["Succes"] = "Employee archived.";



            }

            return RedirectToAction(nameof(Index));
        }




        public async Task <IActionResult> Index(string? statut, string? recherche)
        {
            // 1. Valider le statut : tout ce qui n'est pas attendu devient "Actif"
            if (statut != StatutEmploye.Actif && statut != StatutEmploye.Inactif && statut != "Tous")
                statut = StatutEmploye.Actif;

            // 2. "Tous" = aucun filtre, donc on passe null au service
            var employes = await _employeService.GetAllEmployesAsync(
                statut == "Tous" ? null : statut,
                recherche);

            // 3. Le ViewModel renvoie aussi les choix, pour que le formulaire les réaffiche
            var viewModel = new EmployesIndexViewModel
            {
                Employes = employes,
                Statut = statut,
                Recherche = recherche
            };

            return View(viewModel);   // le paramètre doit être là
        }

        private async Task ChargerListesAsync(EmployeViewModel viewModel)
        {
            viewModel.DepartementsDisponibles = await _departementService.GetAllDepartementsAsync();

            var actifs = await _employeService.GetAllEmployesAsync(StatutEmploye.Actif);
            viewModel.SuperviseursDisponibles = actifs.Where(e => e.Id != viewModel.Id).ToList();
        }

    }
}
