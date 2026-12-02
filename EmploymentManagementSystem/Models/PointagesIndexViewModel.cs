using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data.Entities;
using System.Net.Sockets;

namespace EmploymentManagementSystem.Models
{
    public class PointagesIndexViewModel
    {
        public List<PointageDetail> ?Pointages { get; set; } = new();
       public List<Employe>? EmployesDisponibles { get; set; }
        public int? EmployeId { get; set; }
        public DateOnly? Debut { get; set; }
        public DateOnly? Fin { get; set; }

        // Totaux calculés à la lecture, rien n'est stocké
        public double TotalHeures => Pointages.Sum(d => d.HeuresTravaillees);
        public double TotalRetardMinutes => Pointages.Sum(d => d.RetardMinutes);
        public double TotalHeuresSupp => Pointages.Sum(d => d.HeuresSupplementaires);
    }
}
