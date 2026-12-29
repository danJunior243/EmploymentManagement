using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmploymentManagement.BLL.Services
{
    public class FormationService
    {
        private readonly ApplicationDbContext _context;

        public FormationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- Catalogue ---

        public async Task<List<Formation>> GetFormationsAsync(bool seulementActives)
        {
            var query = _context.Formations.AsQueryable();   // plus de Include(f => f.Id)

            if (seulementActives)
                query = query.Where(f => f.Actif);

            return await query.OrderBy(f => f.Titre).ToListAsync();
        }

        public async Task<Formation?> GetFormationByIdAsync(int formationId)
        {
            return await _context.Formations                  // "Formations" au pluriel, sans OrderBy
                .FirstOrDefaultAsync(f => f.Id == formationId);
        }

        public async Task<(bool Succes, string? Erreur)> CreateFormationAsync(Formation formation)
        {
            var titre = formation.Titre?.Trim() ?? "";

            // 1. Valider d'abord le contenu, avant d'interroger la base
            if (string.IsNullOrWhiteSpace(titre))
                return (false, "The title cannot be empty.");
            if (formation.DureeHeures <= 0)
                return (false, "The duration must be greater than zero.");

            // 2. Pas de doublon (sans tenir compte de la casse)
            bool existe = await _context.Formations
                .AnyAsync(x => x.Titre.ToLower() == titre.ToLower());
            if (existe)
                return (false, "A training with this title already exists.");

            // 3. On impose ce qui ne vient pas du formulaire
            formation.Id = 0;
            formation.Titre = titre;
            formation.Actif = true;

            _context.Formations.Add(formation);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succes, string? Erreur)> UpdateFormationAsync(Formation formation)
        {
            // On recharge la formation existante
            var existante = await _context.Formations.FirstOrDefaultAsync(f => f.Id == formation.Id);
            if (existante == null)
                return (false, "Training not found.");

            var titre = formation.Titre?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(titre))
                return (false, "The title cannot be empty.");
            if (formation.DureeHeures <= 0)
                return (false, "The duration must be greater than zero.");

            // Aucune AUTRE formation ne doit avoir ce titre
            bool existe = await _context.Formations
                .AnyAsync(x => x.Titre.ToLower() == titre.ToLower() && x.Id != formation.Id);
            if (existe)
                return (false, "Another training with this title already exists.");

            // On copie seulement les champs modifiables (jamais Actif)
            existante.Titre = titre;
            existante.Description = formation.Description;
            existante.DureeHeures = formation.DureeHeures;

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succes, string? Erreur)> ChangerActifAsync(int formationId)
        {
            var formation = await _context.Formations.FirstOrDefaultAsync(f => f.Id == formationId);
            if (formation == null)
                return (false, "Training not found.");

            formation.Actif = !formation.Actif;     // on inverse
            await _context.SaveChangesAsync();
            return (true, null);
        }

        // --- Inscriptions ---

        public async Task<List<InscriptionFormation>> GetInscriptionsEmployeAsync(int employeId)
        {
            return await _context.InscriptionsFormations
                .Include(i => i.Formation)
                .Where(i => i.EmployeId == employeId)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }

        public async Task<(bool Succes, string? Erreur)> InscrireAsync(int employeId, int formationId)
        {
            var formation = await _context.Formations.FirstOrDefaultAsync(f => f.Id == formationId);

            if (formation == null) return (false, "Training not found.");
            if (!formation.Actif) return (false, "This training is no longer available.");

            bool dejaInscrit = await _context.InscriptionsFormations
                .AnyAsync(i => i.EmployeId == employeId && i.FormationId == formationId);
            if (dejaInscrit) return (false, "You are already enrolled in this training.");

            _context.InscriptionsFormations.Add(new InscriptionFormation
            {
                EmployeId = employeId,
                FormationId = formationId,
                DateInscription = DateTime.UtcNow,
                Statut = StatutInscription.Inscrit
            });
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<bool> TerminerAsync(int inscriptionId, int? employeIdConnecte)
        {
            if (employeIdConnecte == null) return false;

            var inscription = await _context.InscriptionsFormations
                .FirstOrDefaultAsync(i => i.Id == inscriptionId);

            if (inscription == null) return false;
            if (inscription.EmployeId != employeIdConnecte) return false;   // seulement le propriétaire
            if (inscription.Statut != StatutInscription.Inscrit) return false;

            inscription.Statut = StatutInscription.Termine;
            inscription.DateCompletion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        

    }
}