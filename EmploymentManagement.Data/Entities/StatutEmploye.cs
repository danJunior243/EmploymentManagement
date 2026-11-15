using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.Data.Entities
{
    public class StatutEmploye
    {

        public const string Actif = "Actif";
        public const string Inactif = "Inactif";

        public static readonly List<string> Tous = new() { Actif, Inactif };
    }
}
