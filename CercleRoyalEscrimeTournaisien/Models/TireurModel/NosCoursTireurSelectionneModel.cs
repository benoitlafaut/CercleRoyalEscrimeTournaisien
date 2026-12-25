using CercleRoyalEscrimeTournaisien.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication1.Models;

namespace CercleRoyalEscrimeTournaisien 
{
    [Serializable]
    public class NosCoursTireurSelectionneModel
    {
        private HttpServerUtilityBase _serverTmp { get; set; }
        public NosCoursTireurSelectionneModel(HttpServerUtilityBase serverTmp)
        {
            this._serverTmp = serverTmp;            
        }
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

        public List<NosCoursData> ListDesCoursPourTireurSelectionne 
        {
            get
            {
                NosCoursDBMapper nosCoursDBMapper = new NosCoursDBMapper();
                List<NosCoursData> nosCoursData = nosCoursDBMapper.GetTableNosCoursData(_serverTmp);

                List<NosCoursData>  nosCoursDataTmp = nosCoursData.Where(x=>x.ForWhoBelongVideo == GuidConstantes.GuidAllTireurNosCours.ToString() || x.ForWhoBelongVideo == TireurSelectionne.GuidTireur).ToList();

                return nosCoursDataTmp.OrderByDescending(x=>Convert.ToDateTime(x.Date)).ToList();
            }
        }
    }
}