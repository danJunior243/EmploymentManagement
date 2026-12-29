using EmploymentManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;
namespace EmploymentManagementSystem.Models
{
    public class FormationsIndexViewModel
    {
        public List<Formation> Formations { get; set; } = new List<Formation>();
        public List<int> FormationsInscrites { get; set; } = new List<int>();
        public bool PeutSinscrire { get; set; } = false;
    }
}
