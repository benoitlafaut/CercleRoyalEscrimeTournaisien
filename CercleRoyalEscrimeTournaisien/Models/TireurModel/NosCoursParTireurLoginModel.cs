using CercleRoyalEscrimeTournaisien.Mappers;
using System;
using System.Collections.Generic;
using System.Web;

namespace CercleRoyalEscrimeTournaisien
{
    [Serializable]    
    public class NosCoursParTireurLoginModel
    {
        private string period2026_2027 = "2026-2027";
        private HttpServerUtilityBase _serverTmp { get; set; }
        public NosCoursParTireurLoginModel(HttpServerUtilityBase serverTmp)
        {
            this._serverTmp = serverTmp;
            GetTireurs();
        }

        private void GetTireurs()
        {
            System.Web.HttpContext.Current.Session.Remove("ChargerTableListeTireursDataSession");
            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            Tireurs = baseDeDonnéesMapper.GetTableListeTireursData(_serverTmp, period2026_2027, true);         
        }

        public string UserNameSelectionne { get; set; }
        public string PasswordSelectionne { get; set; }
        public List<TableListeTireursData> Tireurs { get; set; }
    }  
}