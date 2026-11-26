using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace EmploymentManagement.BLL.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly CongeService _congeService;
        public DashboardService(ApplicationDbContext context,CongeService congeservice)
        {
            _context = context;
            _congeService=congeservice;
        }
        public async Task<DashboardAdmin> GetDashboardAdminAsync()
        {       /*
                 Construit les chiffres du tableau de bord de l'administrateur.
                 Chaque chiffre est calculé par la base avec une seule requête : on ne rapatrie aucun employé ni congé.

                 - Employés actifs : nombre d'employés dont le statut est "Actif"
                 - Départements : nombre total de départements
                 - Congés en attente : nombre de demandes au statut "En attente"
                 - Absences non justifiées : nombre d'absences du mois courant dont Justifiee est faux.
                   Le mois va du 1er (inclus) jusqu'au 1er du mois suivant (exclu), ce qui marche pour tous les mois
                 - Masse salariale : somme des salaires annuels des employés actifs, divisée par 12.
                   C'est une estimation : elle ne tient pas compte des déductions
                 - Paie générée : vrai si une paie existe déjà pour le mois courant (sert à l'alerte)
                 - Répartition : nombre d'employés actifs par département, du plus grand au plus petit.
                   GroupBy est exécuté par la base, puis on construit les records en mémoire,
                   car PostgreSQL ne sait pas construire un record à l'intérieur de la requête
                */
            var employesActifs= await _context.Employes.CountAsync(e => e.StatutEmployes == StatutEmploye.Actif);
            var departements = await _context.Departements.CountAsync();
            var congesEnAttente = await _context.Conges.CountAsync(c=>c.Statut==StatutConge.EnAttente);

            var maintenant = DateTime.UtcNow;
            var debutMois = new DateTime(maintenant.Year, maintenant.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var debutMoisSuivant = debutMois.AddMonths(1);

            int absencesNonJustifiees = await _context.Absences
                .CountAsync(a => !a.Justifiee
                              && a.DateAbsence >= debutMois
                              && a.DateAbsence < debutMoisSuivant);
            decimal salairesAnnuels = await _context.Employes
                       .Where(e => e.StatutEmployes == StatutEmploye.Actif)
                       .SumAsync(e => e.Salaire);
            decimal masseSalariale = Math.Round(salairesAnnuels / 12m, 2);
            bool paieGeneree = await _context.Paies.AnyAsync(p => p.Mois == debutMois);
            var repartitionBrute = await _context.Employes
                                         .Where(e => e.StatutEmployes == StatutEmploye.Actif)
                                         .GroupBy(e => e.Departement.NomDepartement)             
                                          .Select(g => new { Nom = g.Key, Nb = g.Count() })       
                                          .ToListAsync();
            var repartition = repartitionBrute
                  .OrderByDescending(r => r.Nb)                            // le plus grand département en premier
                  .Select(r => new RepartitionDepartement(r.Nom, r.Nb))    // on construit les records
                  .ToList();

            return new DashboardAdmin(
                    employesActifs,
                    departements,
                    congesEnAttente,
                    absencesNonJustifiees,
                    masseSalariale,
                    paieGeneree,
                    repartition);


        }
        /// <summary>
        /// Chiffres du tableau de bord d'un employé : son solde de congés payés,
        /// ses demandes en attente et son prochain congé approuvé (null s'il n'y en a pas).
        /// </summary>

        public async Task<DashboardEmploye> GetDashboardEmployeAsync(int employeId)
        {

            var aujourdhui = DateTime.UtcNow.Date;
            var solde = await _congeService.GetSoldeCongesAsync(employeId, aujourdhui.Year);
            var demandes = await _context.Conges.CountAsync(c => c.EmployeId == employeId && c.Statut == StatutConge.EnAttente);
            var prochain = await _context.Conges
                                  .Where(c => c.EmployeId == employeId
                                         && c.Statut == StatutConge.Approuve
                                         && c.DateFin >= aujourdhui)
                                .OrderBy(c => c.DateDebut)
                                .FirstOrDefaultAsync();




            return new DashboardEmploye(
                    solde,
                    demandes,
                    prochain
                     );



        }




    }
}
