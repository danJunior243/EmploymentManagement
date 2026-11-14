using EmploymentManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmploymentManagement.Data.Entities;

namespace EmploymentManagement.BLL.Services
{
    public record RepartitionDepartement(string Departement, int NbEmployes);

    public record DashboardAdmin(
        int EmployesActifs,
        int NbDepartements,
        int CongesEnAttente,
        int AbsencesNonJustifiees,
        decimal MasseSalarialeMensuelle,
        bool PaieDuMoisGeneree,
        List<RepartitionDepartement> Repartition);

    public record DashboardEmploye(
        SoldeConges Solde,
        int DemandesEnAttente,
        Conges? ProchainConge);
}
