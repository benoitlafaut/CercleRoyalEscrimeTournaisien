using CercleRoyalEscrimeTournaisien.Mappers;
using CercleRoyalEscrimeTournaisien.Models;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;


namespace CercleRoyalEscrimeTournaisien
{ 
    [RoutePrefix("NosCours")]
    public class NosCoursController : Controller
    {
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("Index")]
        public ActionResult Index()
        {
            return View(new AddUrlToDBModel(Server));
        }

        [HttpPost]
        public ActionResult SaveUrl(string sujet, string date, string url1, string url2, string forWhoBelongVideoSelected)
        {
            string dateOutput = string.Empty;

            var path = Server.MapPath("/App_Data/NosCours.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQuery = "INSERT INTO TableNosCours ([Sujet], [Date], [Url1], [Url2], [ForWhoBelongVideo])" +
                 " Values (@param1, @param2,@param3, @param4, @param5)";

            if (DateTime.TryParseExact(date, "yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out DateTime dateInput))
            {
                dateOutput = dateInput.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@param1", sujet);
                    cmd.Parameters.AddWithValue("@param2", dateOutput);
                    cmd.Parameters.AddWithValue("@param3", url1);
                    cmd.Parameters.AddWithValue("@param3", url2);
                    cmd.Parameters.AddWithValue("@param5", forWhoBelongVideoSelected);

                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            return Json(new { Success = true });
        }

        public ActionResult VoirPdf(string guidId, bool fileSrt = false)
        {
            List<Fichier> listDesFichiersPourTireurSelectionne = this.GetValueStartsWith<List<Fichier>>("GetListDesFichiersPourTireurSelectionne");
            
            Uri fileUrl;
            if (fileSrt)
            {
                fileUrl = listDesFichiersPourTireurSelectionne.FirstOrDefault(x => x.GuidId.ToString() == guidId).Url2Fichier;
            }
            else
            {
                fileUrl = listDesFichiersPourTireurSelectionne.FirstOrDefault(x => x.GuidId.ToString() == guidId).Url1Fichier;
            }

            NosCoursDBMapper nosCoursDBMapper = new NosCoursDBMapper();
            var download = nosCoursDBMapper.GetFile(fileUrl);
            
            var cookie = new HttpCookie("pdf_dl_" + guidId, "done")
            {
                Path = "/",
                HttpOnly = false, // doit être lisible par JS
                Expires = DateTime.UtcNow.AddMinutes(5)
            };
            Response.Cookies.Add(cookie);

            return File(download.Stream.ToArray(), "application/octet-stream", download.FileName);
        }

        private T GetValueStartsWith<T>(string key)
        {
            var lastSessionKey = System.Web.HttpContext.Current.Session.Keys.Cast<string>()
                .LastOrDefault(x => x.StartsWith(key));

            if (string.IsNullOrEmpty(lastSessionKey))
                return default(T);

            return (T)Convert.ChangeType(System.Web.HttpContext.Current.Session[lastSessionKey], typeof(T));
        }
    }  
}