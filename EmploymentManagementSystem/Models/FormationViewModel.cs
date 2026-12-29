using EmploymentManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;
namespace EmploymentManagementSystem.Models
{
    public class FormationViewModel
    {
       public int Id { get; set; }
        [Required(ErrorMessage = "Le titre est obligatoire"), StringLength(100, ErrorMessage = "Le titre ne peut pas dépasser 100 caractères")]
        public string Titre { get; set; } = string.Empty;
        [Required(ErrorMessage = "La description est obligatoire"), StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La durée en heures est obligatoire"), Range(1, 500, ErrorMessage = "La durée en heures doit être un nombre positif")]
        public int? DureeHeures { get; set; }






    }
}
