using EmploymentManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace EmploymentManagementSystem.Models
{
    public class EmployeViewModel
    {

        public int Id { get; set; }
        public int? SuperviseurId { get; set; }
        [Required]
        public string NomEmployes { get; set; }
        [Required, EmailAddress]
        public string EmailEmployes { get; set; }
        public string Poste { get; set; }
        [Required(ErrorMessage = "Le statut est obligatoire")]
        //[AllowedValues] existe depuis .NET 8. Il vérifie côté serveur que la valeur reçue fait partie de la liste, donc une valeur modifiée à la main est refusée avec ce message
        [AllowedValues(StatutEmploye.Actif, StatutEmploye.Inactif,
        ErrorMessage = "Le statut doit être Actif ou Inactif")]
        public string StatutEmployes { get; set; }
        public DateTime DateEmbauche { get; set; }
        public decimal Salaire { get; set; }

        public int DepartementId { get; set; }
        public List<Employe>? SuperviseursDisponibles { get; set; }





        public List<Departement>? DepartementsDisponibles { get; set; }
    }
}
