using EmploymentManagement.Data.Entities;
namespace EmploymentManagementSystem.Models
{
    public class EmployesIndexViewModel
    {
        public List<Employe> Employes { get; set; } = new();
        public string Statut { get; set; } = StatutEmploye.Actif;   // "Actif", "Inactif" ou "Tous"
        public string? Recherche { get; set; }


    }
}
