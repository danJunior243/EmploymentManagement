using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.Data.Entities
{
    public class Pointage
    {
        public int Id { get; set; }
        public int EmployeId { get; set; }
        public Employe Employe { get; set; } = null!;
        public DateOnly Date { get; set; }
        public TimeOnly HeureArrivee { get; set; }
        public TimeOnly HeureDepart { get; set; }

    }
}
