using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.Data.Entities
{
    public class RegleTemps
    {
        public static readonly TimeOnly HeureDebutPrevue = new(9, 0);
        public const double HeuresPrevuesParJour = 8;
    }
}
