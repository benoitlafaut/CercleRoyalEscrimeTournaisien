using CercleRoyalEscrimeTournaisien.Models;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.Playwright;
using System;
using System.Data.OleDb;
using System.Globalization;
using System.Threading.Tasks;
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
        public async Task<JsonResult> VoirPdf(string url)
        {
            using (var playwright = await Playwright.CreateAsync())
            {
                var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true, // Passez à false pour observer le chargement / debug
                    Channel = "chrome"
                });
                var context = await browser.NewContextAsync(new BrowserNewContextOptions
                {
                    AcceptDownloads = true
                });
                var page = await context.NewPageAsync();
                page.SetDefaultTimeout(30000);

                await page.GotoAsync(url, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle
                });

                var button = page.Locator(".BrowserPreviewDownloadButton a");
                string fileToDownload = button.GetAttributeAsync("href").Result;

                return Json(new { fileToDownload }, JsonRequestBehavior.AllowGet);
            }
        }
    }  
}