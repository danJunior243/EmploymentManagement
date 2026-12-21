using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentManagement.Data.Entities
{
    public class InscriptionFormation
    {
        public int Id { get; set; }

        public int EmployeId { get; set; }
        public Employe Employe { get; set; } = null!;

        public int FormationId { get; set; }
        public Formation Formation { get; set; } = null!;

        public DateTime DateInscription { get; set; }   // UTC
        public string Statut { get; set; } = StatutInscription.Inscrit;
        public DateTime? DateCompletion { get; set; }   // null tant que non terminée
    }
}
