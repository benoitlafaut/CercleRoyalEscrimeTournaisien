using CercleRoyalEscrimeTournaisien.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        
        public ActionResult CheckPdf(string guidId, bool fileSrt = false)
        {
            var listDesFichiersPourTireurSelectionne = this.GetValueStartsWith<List<Fichier>>("GetListDesFichiersPourTireurSelectionne");
            var fichier = listDesFichiersPourTireurSelectionne?.FirstOrDefault(x => x.GuidId.ToString() == guidId);
            var fileUrl = fileSrt ? fichier?.Url2Fichier : fichier?.Url1Fichier;
            var fileName = (Path.GetFileName(fileUrl.AbsolutePath)).Replace("\"", "_");

            string localPath = fileUrl.IsFile ? fileUrl.LocalPath : fileUrl.ToString();

            localPath = Uri.UnescapeDataString(localPath);

            return Json(new { success = System.IO.File.Exists(localPath) }, JsonRequestBehavior.AllowGet);           
        }
        public ActionResult VoirPdf(string guidId, bool fileSrt = false)
        {
            var listDesFichiersPourTireurSelectionne = this.GetValueStartsWith<List<Fichier>>("GetListDesFichiersPourTireurSelectionne");
            var fichier = listDesFichiersPourTireurSelectionne?.FirstOrDefault(x => x.GuidId.ToString() == guidId);
            var fileUrl = fileSrt ? fichier?.Url2Fichier : fichier?.Url1Fichier;
            var fileName = (Path.GetFileName(fileUrl.AbsolutePath)).Replace("\"", "_");

            string localPath = fileUrl.IsFile ? fileUrl.LocalPath : fileUrl.ToString();

            localPath = Uri.UnescapeDataString(localPath);

            if (!System.IO.File.Exists(localPath))
            {
                Response.StatusCode = 204;
                return new HttpStatusCodeResult(204, "Fichier introuvable.");
            }

            return File(fileUrl.LocalPath, "application/octet-stream", fileName);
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