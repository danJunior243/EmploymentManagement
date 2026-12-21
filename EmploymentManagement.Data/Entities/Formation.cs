using System;
using System.Collections.Generic;
using System.Text;

namespace EmploymentManagement.Data.Entities
{
   public class Formation
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DureeHeures { get; set; }          // durée en heures
        public bool Actif { get; set; } = true;

        public List<InscriptionFormation> Inscriptions { get; set; } = new();


    }
}
