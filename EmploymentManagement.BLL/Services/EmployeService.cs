using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EmploymentManagement.BLL.Services
{

    /// <summary>
    /// Service métier pour la gestion des employés.
    /// Contient toute la logique liée aux employés (F1.1 à F1.5 de l'état de besoin).
    /// Le Controller ne doit jamais appeler _context directement, seulement ce service.
    /// </summary>

    public class EmployeService
    {
        // Contexte de la bd cette variable nous permet d'acceder à la base des données
        private readonly ApplicationDbContext _context;

        public EmployeService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne la liste de tous les employés, avec leur département associé.
        /// Utilisé pour la vue Index (liste complète des employés).
        /// </summary>
        public async Task<List<Employe>> GetAllEmployesAsync(string? statut = null, string? recherche = null)
        {
            // On part d'une requête sans filtre, avec le département chargé
            var query = _context.Employes
                .Include(e => e.Departement)
                .AsQueryable();

            // Filtre 1 : le statut, seulement s'il est fourni
            if (!string.IsNullOrWhiteSpace(statut))
                query = query.Where(e => e.StatutEmployes == statut);

            // Filtre 2 : la recherche, seulement si elle est fournie.
            // ToLower des deux côtés pour ignorer la casse.
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var texte = recherche.Trim().ToLower();
                query = query.Where(e => e.NomEmployes.ToLower().Contains(texte)
                                      || e.Poste.ToLower().Contains(texte)
                                      || e.Departement.NomDepartement.ToLower().Contains(texte)
                                      || (e.Superviseur != null && e.Superviseur.NomEmployes.ToLower().Contains(texte)));
            }

            // La requête n'est exécutée qu'ici
            return await query.OrderBy(e => e.NomEmployes).ToListAsync();

        }

        /// <summary>
        /// Retourne un employé précis par son Id, avec son département.
        /// Retourne null si aucun employé ne correspond à cet Id.
        /// </summary>
        public async Task<Employe> GetEmployeByIdAsync(int id)
        {

            var employe = await _context.Employes
                    .Include(e => e.Departement)
                    .Include(e => e.Superviseur)
                    .FirstOrDefaultAsync(e => e.Id == id);
            return employe;

        }

        /// <summary>
        /// Crée un nouvel employé en base de données.
        /// Après SaveChangesAsync, l'Id généré par PostgreSQL est automatiquement
        /// rempli dans l'objet employe retourné.
        /// </summary>
        public async Task<(bool Succes, string? Erreur)> CreateEmployeAsync(Employe employe)
        {
            // Nouvel employé : pas encore d'Id, donc on passe null pour employeId
            var erreur = await ValiderSuperviseurAsync(null, employe.SuperviseurId);
            if (erreur != null)
                return (false, erreur);

            _context.Employes.Add(employe);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        /// <summary>
        /// Met à jour un employé existant avec les nouvelles valeurs fournies.
        /// </summary>
        public async Task<(bool Succes, string? Erreur)> UpdateEmployeAsync(Employe employe)
        {
            // Le superviseur actuellement enregistré en base (lecture seule, sans suivi)
            var ancienSuperviseurId = await _context.Employes
                .AsNoTracking()
                .Where(e => e.Id == employe.Id)
                .Select(e => e.SuperviseurId)
                .FirstOrDefaultAsync();

            // On ne valide que si le superviseur a changé
            if (employe.SuperviseurId != ancienSuperviseurId)
            {
                var erreur = await ValiderSuperviseurAsync(employe.Id, employe.SuperviseurId);
                if (erreur != null)
                    return (false, erreur);
            }

            _context.Employes.Update(employe);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        /// <summary>
        /// Archive un employé (soft delete) : passe son statut à "Inactif"
        /// plutôt que de supprimer réellement la ligne, pour conserver l'historique.
        /// Ne fait rien si l'Id ne correspond à aucun employé.
        /// </summary>
        public async Task<(bool Succes, string? Erreur)> ArchiveEmployeAsync(int id)
        {
            var employe = await _context.Employes.FirstOrDefaultAsync(e => e.Id == id);
            if (employe == null)
                return (false, "Employee not found.");

            // Refus si l'employé supervise encore des employés actifs
            var aEquipeActive = await _context.Employes
                .AnyAsync(e => e.SuperviseurId == id
                            && e.StatutEmployes == StatutEmploye.Actif);

            if (aEquipeActive)
                return (false, "Cannot archive this employee: they still supervise active employees. Reassign their team first.");

            employe.StatutEmployes = StatutEmploye.Inactif;
            await _context.SaveChangesAsync();
            return (true, null);
        }

        // Retourne null si le superviseur est valide, sinon le message d'erreur
        private async Task<string?> ValiderSuperviseurAsync(int? employeId, int? superviseurId)
        {
            // Règle 1 : aucun superviseur = valide
            if (superviseurId == null)
                return null;


            // Règle 2 : pas son propre superviseur
            if (superviseurId == employeId)
                return "An employee cannot be their own supervisor.";

            // Règle 3 : le superviseur existe et est actif
            var superviseur = await _context.Employes.FindAsync(superviseurId.Value);
            if (superviseur == null || superviseur.StatutEmployes != StatutEmploye.Actif)
                return "The selected supervisor does not exist or is not active.";

            // Règle 4 : pas de boucle. On remonte la chaîne à partir du superviseur choisi.
            var courant = superviseur;
            var visites = new HashSet<int>();       // garde-fou : évite une boucle infinie si des données étaient déjà incohérentes

            while (courant.SuperviseurId != null && visites.Add(courant.Id))
            {
                if (courant.SuperviseurId == employeId)
                    return "This choice would create a loop in the hierarchy.";

                courant = await _context.Employes.FindAsync(courant.SuperviseurId.Value);
                if (courant == null)
                    break;
            }

            return null;
        }

        public async Task<List<NoeudOrganigramme>> GetOrganigrammeAsync()
        {
            // 1. UNE seule requête : tous les employés actifs, avec leur département
            var actifs = await _context.Employes
                .Include(e => e.Departement)
                .Where(e => e.StatutEmployes == StatutEmploye.Actif)
                .OrderBy(e => e.NomEmployes)
                .ToListAsync();

            // 2. Regrouper par superviseur : parSuperviseur[5] donne les subordonnés de l'employé 5
            //    (une liste vide s'il n'en a pas)
            var parSuperviseur = actifs
                .Where(e => e.SuperviseurId != null)
                .ToLookup(e => e.SuperviseurId!.Value);

            // 3. Les racines : sans superviseur, ou dont le superviseur n'est pas dans la liste des actifs
            var ids = actifs.Select(e => e.Id).ToHashSet();
            var racines = actifs
                .Where(e => e.SuperviseurId == null || !ids.Contains(e.SuperviseurId.Value))
                .ToList();

            // 4. Construction récursive de l'arbre
            var visites = new HashSet<int>();      // garde-fou contre une boucle infinie

            NoeudOrganigramme Construire(Employe employe)
            {
                visites.Add(employe.Id);

                var enfants = new List<NoeudOrganigramme>();
                foreach (var sub in parSuperviseur[employe.Id])
                {
                    // à écrire : si sub n'a pas encore été visité, ajouter Construire(sub) à enfants

                    if (!visites.Contains(sub.Id))
                    {
                        enfants.Add(Construire(sub));
                    }
                }

                return new NoeudOrganigramme(employe, enfants);
            }

            // à écrire : retourner la liste des nœuds construits à partir des racines
            return racines.Select(r => Construire(r)).ToList();
        }







    }
}
