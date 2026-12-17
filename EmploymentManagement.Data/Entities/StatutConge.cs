using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.Data.Entities
{
    //On crée cette classe car on ne veut plus pouvoir affiché du texte dur dans le code au contraire on veut mettre cela dans des proprietés
    public static class StatutConge
    {
        public const string EnAttente = "En attente";
        public const string Approuve = "Approuvé";
        public const string Refuse = "Refusé";
        public const string Annule = "Annulé";


    }


}
