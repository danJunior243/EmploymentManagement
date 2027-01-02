using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EmploymentManagement.BLL.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuditService> _logger;
        public AuditService(ApplicationDbContext context, ILogger<AuditService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task EnregistrerAsync(string? utilisateurId,
            string utilisateurNom,
            string action,
            string entite,
            int? entiteId = null,
            string? details = null)
        {
            try
            {


                _context.JournalAudits.Add(new JournalAudit
                {
                    DateUtc = DateTime.UtcNow,
                    UtilisateurId = utilisateurId,
                    UtilisateurNom = utilisateurNom,
                    Action = action,
                    Entite = entite,
                    EntiteId = entiteId,
                    Details = details
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                // Le journal ne doit jamais bloquer l'action de l'utilisateur
                _logger.LogError(ex, "Audit log failed for action {Action}", action);
            }
            
        }

        public async Task <List<JournalAudit>> GetJournalAsync(DateTime? dateDebut = null, DateTime? dateFin = null, string? action = null,
    string? utilisateur = null,
    int maxLignes = 200)
        {
            var query = _context.JournalAudits.AsQueryable();
            if (dateDebut.HasValue)
            {
                var debut = DateTime.SpecifyKind(dateDebut.Value.Date, DateTimeKind.Utc);
                query = query.Where(j => j.DateUtc >= debut);
            }
            if (dateFin.HasValue)
            {
                // Jusqu'à la fin de la journée choisie (exclusif sur le lendemain à minuit)
                var finExclusive = DateTime.SpecifyKind(dateFin.Value.Date.AddDays(1), DateTimeKind.Utc);
                query = query.Where(j => j.DateUtc < finExclusive);
            }
            //On recuperer l'action qui a été effectuée
            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(j => j.Action == action);

            if (!string.IsNullOrWhiteSpace(utilisateur))
            {
                var texte = utilisateur.Trim().ToLower();
                query = query.Where(j => j.UtilisateurNom.ToLower().Contains(texte));
            }
            return await query
                   .OrderByDescending(j => j.DateUtc)
                   .Take(maxLignes)
                   .ToListAsync();

        }
    }
}
