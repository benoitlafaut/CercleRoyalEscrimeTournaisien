using CercleRoyalEscrimeTournaisien.Mappers;
using System;
using System.Collections.Generic;
using WebApplication1.Models;

namespace CercleRoyalEscrimeTournaisien 
{
    [Serializable]
    public class NosCoursTireurSelectionneModel
    {
        public NosCoursTireurSelectionneModel()
        {
        }
        public Categorie Categorie 
        {
            get { return ListGuidTireur.SearchCategorie(Convert.ToDateTime(TireurSelectionne?.Birthdate).Year); }
        }  
        
        public string BirthDate
        {
            get { return Convert.ToDateTime(TireurSelectionne.Birthdate).Year.ToString(); }
        }       
       
        public TableListeTireursData TireurSelectionne { get; set; }
        public List<Fichier> ListDesFichiersPourTireurSelectionne 
        {
            get 
            { 
                NosCoursDBMapper nosCoursDBMapper = new NosCoursDBMapper();
                return nosCoursDBMapper.GetListDesFichiersPourTireurSelectionne(TireurSelectionne);
            }
        }
    }

    public class Fichier
    {
        public Guid GuidId { get; set; }
        public string NomFichier { get; set; }
        public Uri Url1Fichier { get; set; }
        public Uri Url2Fichier { get; set; }
        public string NomFichierWithoutExtension { get; set; }
        public DateTime Date { get; set; }
    }
}