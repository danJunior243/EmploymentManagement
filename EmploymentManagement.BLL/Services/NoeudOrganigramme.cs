using System;
using System.Collections.Generic;
using System.Text;
using EmploymentManagement.Data.Entities;

namespace EmploymentManagement.BLL.Services
{
   
    public record NoeudOrganigramme(Employe Employe, List<NoeudOrganigramme> Subordonnes);
}
