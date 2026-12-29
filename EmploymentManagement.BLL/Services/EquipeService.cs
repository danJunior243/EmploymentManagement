using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentManagement.BLL.Services
{
    public class EquipeService
    {
        private readonly ApplicationDbContext _context;

        public EquipeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MembreEquipe>> GetEquipeAsync(int superviseurId)
        {
            // 1. Les subordonnés directs actifs (une requête)
            var equipe = await _context.Employes
                .Include(e => e.Departement)
                .Where(e => e.SuperviseurId == superviseurId
                         && e.StatutEmployes == StatutEmploye.Actif)
                .OrderBy(e => e.NomEmployes)
                .ToListAsync();

            var ids = equipe.Select(e => e.Id).ToList();



            var formations=await _context.InscriptionsFormations
                .Where(i => ids.Contains(i.EmployeId))
                .GroupBy(i => new { i.EmployeId, i.Statut })
                .Select(g => new { g.Key.EmployeId, g.Key.Statut, Nb = g.Count() })
                .ToListAsync();
            var formationsEnCours = formations
                .Where(f => f.Statut == StatutInscription.Inscrit)
                .ToDictionary(f => f.EmployeId, f => f.Nb);
            var formationsTerminees = formations
                .Where(f => f.Statut == StatutInscription.Termine)
                .ToDictionary(f => f.EmployeId, f => f.Nb);

            // 2. Congés en attente, comptés par employé (une seule requête pour toute l'équipe)
            var congesEnAttente = await _context.Conges
                .Where(c => ids.Contains(c.EmployeId) && c.Statut == StatutConge.EnAttente)
                .GroupBy(c => c.EmployeId)
                .Select(g => new { EmployeId = g.Key, Nombre = g.Count() })
                .ToDictionaryAsync(x => x.EmployeId, x => x.Nombre);

            // 3. Absences du mois courant, comptées par employé
            var debutMois = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var debutMoisSuivant = debutMois.AddMonths(1);

            var absencesCeMois = await _context.Absences
                                .Where(a => ids.Contains(a.EmployeId) && a.DateAbsence >= debutMois && a.DateAbsence < debutMoisSuivant)
                                .GroupBy(a => a.EmployeId)
                                .Select(g => new { EmployeId = g.Key, Nombre = g.Count() })
                                .ToDictionaryAsync(x => x.EmployeId, x => x.Nombre);

            // 4. On assemble le résultat. GetValueOrDefault donne 0 si l'employé n'a rien dans le dictionnaire

            //Pour chaque membre de l’équipe, on crée un MembreEquipe avec l’employé, son nombre de congés en attente et son nombre d’absences du mois.
            //Pour ceux qui n’ont rien dans le dictionnaire,
            //GetValueOrDefault retourne 0 au lieu de planter.
            return equipe.Select(e => new MembreEquipe(
                e,
                congesEnAttente.GetValueOrDefault(e.Id),
                absencesCeMois.GetValueOrDefault(e.Id),
                formationsEnCours.GetValueOrDefault(e.Id),
                formationsTerminees.GetValueOrDefault(e.Id)
            )).ToList();
        }


    }
}
