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
   
    public class PointageService
    {
        private readonly ApplicationDbContext _context;
        public PointageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PointageDetail>> GetPointagesAsync(int? employeId, DateOnly? debut, DateOnly? fin)
        {
           // TEMPS 1 : la requête, comme pour GetAllEmployesAsync
            var query = _context.Pointages
                .Include(p => p.Employe)
                .AsQueryable();

            // Filtre 1 : l'employé, seulement s'il est fourni
            if (employeId != null)
                query = query.Where(p=>p.EmployeId == employeId);

            // Filtre 2 : la date de début, seulement si elle est fournie
            if (debut != null)
                query = query.Where(p=>p.Date >= debut.Value);

            // Filtre 3 : la date de fin, seulement si elle est fournie
            if (fin != null)
                query = query.Where(p=> p.Date <= fin.Value);

            // On exécute la requête une seule fois, triée par date décroissante
            var pointages = await query.OrderByDescending(p => p.Date)
                            .OrderByDescending(p => p.Date)
                            .ThenBy(p => p.Employe.NomEmployes)
                            .ToListAsync();

            // TEMPS 2 : les calculs en mémoire
            var resultat = new List<PointageDetail>();

            foreach (var p in pointages)
            {
                var heures = (p.HeureDepart - p.HeureArrivee).TotalHours;
                var retard = Math.Max(0, (p.HeureArrivee - RegleTemps.HeureDebutPrevue).TotalMinutes);
                var supp = Math.Max(0, heures - RegleTemps.HeuresPrevuesParJour);

                resultat.Add(new PointageDetail(p,heures,retard,supp));
            }

            return resultat;

        }

        public async Task<(bool Succes, string? Erreur)> CreatePointageAsync(Pointage pointage)
        {
            // 1. L'employé existe et est actif
            var employe = await _context.Employes.FindAsync(pointage.EmployeId);
            if (employe==null || employe.StatutEmployes!=StatutEmploye.Actif)
                return (false, "Employé introuvable ou inactif.");

            // 2. Le départ est strictement après l'arrivée
            if (pointage.HeureDepart<=pointage.HeureArrivee)
                return (false, "L'heure de départ doit être après l'heure d'arrivée.");

            // 3. La date n'est pas dans le futur (avec un jour de tolérance, à cause de l'UTC)
            var limite = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
            if (pointage.Date >limite)
                return (false, "La date ne peut pas être dans le futur.");

            // 4. Pas de doublon pour cet employé et ce jour
            var existe = await _context.Pointages
                .AnyAsync(p => p.Employe.Id==employe.Id && p.Date==pointage.Date);
            if (existe)
                return (false, "Un pointage existe déjà pour cet employé à cette date.");

            // 5. Tout est bon : on enregistre
            _context.Pointages.Add(pointage);
            await _context.SaveChangesAsync();
            return (true, null);
        }


    }
}
