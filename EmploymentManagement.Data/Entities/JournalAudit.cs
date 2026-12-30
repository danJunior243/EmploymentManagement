using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentManagement.Data.Entities
{
    public class JournalAudit
    {
        public int Id { get; set; }
        public DateTime DateUtc { get; set; }                       // type date/heure, toujours en UTC
        public string? UtilisateurId { get; set; }                // Id du compte (texte), peut être absent
        public string UtilisateurNom { get; set; } = string.Empty; // e-mail copié au moment de l'action
        public string Action { get; set; } = string.Empty;        // ex.: "Employe.Archive"
        public string Entite { get; set; } = string.Empty;        // ex.: "Employe"
        public int? EntiteId { get; set; }                      // Id concerné, parfois sans objet
        public string? Details { get; set; }

    }
}
