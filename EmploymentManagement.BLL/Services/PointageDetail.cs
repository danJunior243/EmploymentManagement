using EmploymentManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.BLL.Services
{
    public record PointageDetail
    (

            Pointage Pointage,
            double HeuresTravaillees,
            double RetardMinutes,
            double HeuresSupplementaires);
    
}
