using System;
using WebApplication1.Models;

namespace CercleRoyalEscrimeTournaisien 
{
    [Serializable]
    public class NosCoursTireurSelectionneModel
    {
       
        public Categorie Categorie
        {
            get
            {
                return ListGuidTireur.SearchCategorie(Convert.ToDateTime(TireurSelectionne.Birthdate).Year);
            }
        }
        public string BirthDate
        {
            get
            {
                return Convert.ToDateTime(TireurSelectionne.Birthdate).Year.ToString();
            }
        }       
       
        public TableListeTireursData TireurSelectionne { get; set; }
    }
}