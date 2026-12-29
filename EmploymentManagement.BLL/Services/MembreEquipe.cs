using EmploymentManagement.Data.Entities;

namespace EmploymentManagement.BLL.Services;

public record MembreEquipe(Employe Employe, int CongesEnAttente, int AbsencesCeMois,
         int FormationsEnCours, int FormationsTerminees);

