using EmploymentManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;
using System;

namespace EmploymentManagementSystem.Models
{
    public class PointageViewModel
    {

        [Required]
        public int EmployeId { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        [Required]
        public TimeOnly HeureDepart { get; set; }
        [Required]
         public TimeOnly HeureArrivee { get; set; }
        public List<Employe>? EmployesDisponibles { get; set; }
    }
}
