using CercleRoyalEscrimeTournaisien.Mappers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using WebApplication1.Models;

namespace CercleRoyalEscrimeTournaisien.Models
{
    public class AddUrlToDBModel
    {
        private string period2026_2027 = "2026-2027";
        private HttpServerUtilityBase _serverTmp { get; set; }
        public AddUrlToDBModel(HttpServerUtilityBase serverTmp)
        {
            this._serverTmp = serverTmp;            
        }
        public string Url1 { get; set; }
        public string Url2 { get; set; }
        public string Date { get; set; }
        public string ForWhoBelongVideoSelected { get; set; }
        public string Sujet { get; set; }
        public IDictionary<Guid, string> ListDesTireursForNosCours
        {
            get
            {
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(_serverTmp, period2026_2027, true);

                tableTireurs.Insert(0, new TableListeTireursData
                {
                    GuidTireur = GuidConstantes.GuidAllTireurNosCours.ToString(),
                    Prenom = "",
                    Nom = "Pour tous les tireurs"
                });

                return tableTireurs
                    .Where(t => Guid.TryParse(t.GuidTireur, out _))
                    .GroupBy(t => Guid.Parse(t.GuidTireur))
                    .ToDictionary(g => g.Key, g => g.Last().Prenom + " " + g.Last().Nom);               
            }
        }
    }
}