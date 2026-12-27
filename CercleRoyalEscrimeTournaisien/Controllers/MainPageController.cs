using CercleRoyalEscrimeTournaisien.ClassPublic;
using CercleRoyalEscrimeTournaisien.Mappers;
using CercleRoyalEscrimeTournaisien.Models;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using WebApplication1.Models;
using Excel = Microsoft.Office.Interop.Excel;

namespace CercleRoyalEscrimeTournaisien
{
    [RoutePrefix("MainPage")]
    public class MainPageController : Controller
    {
        private static readonly HttpClient SharedClient = new HttpClient();

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("Video")]
        public ActionResult Video()
        {
            System.Web.HttpContext.Current.Session.Add(Constantes.CurrentPage, Constantes.Serialize(Constantes.Video));

            ModelMainPage mainPage = new ModelMainPage
            {
                HasPubAlreadyShowed = Models.MainModel.HasPubAlreadyShowed
            };

            if (Models.MainModel.HasPubAlreadyShowed)
            {
                Models.MainModel.HasPubAlreadyShowed = false;
            }


            return View(mainPage);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("StartPageNew")]
        public ActionResult StartPageNew()
        {
            System.Web.HttpContext.Current.Session.Remove("tireurSelectionne");

            return View();
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("NosCoursParTireurLogin")]
        public ActionResult NosCoursParTireurLogin(string index)
        {
            NosCoursParTireurLoginModel nosCoursParTireurLoginModel = new NosCoursParTireurLoginModel(Server);

            if (!string.IsNullOrEmpty(index))
            {
                string period2026_2027 = "2026-2027";
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(Server, period2026_2027, true);
                TableListeTireursData tireurSelectionne = tableTireurs.FirstOrDefault(x => x.Index.ToString() == index);
                if (tireurSelectionne == null) { return View(nosCoursParTireurLoginModel); }
                nosCoursParTireurLoginModel.UserNameSelectionne = tireurSelectionne.Prenom + " " + tireurSelectionne.Nom;
            }
            
            return View(nosCoursParTireurLoginModel);
        }


        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("ChangeVideo")]
        public ActionResult ChangeVideo(ModelMainPage modelMainPage, int step)
        {
            modelMainPage.CurrentVideo += step;
            if (modelMainPage.CurrentVideo > 4) { modelMainPage.CurrentVideo = 0; }
            if (modelMainPage.CurrentVideo == -1) { modelMainPage.CurrentVideo = 4; }
            return Json(new { mainPage = RenderRazorViewToString(Constantes.Video, modelMainPage) }, JsonRequestBehavior.AllowGet);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("ChangeArtiste")]
        public ActionResult ChangeArtiste(KaraokeViewModel karaokeViewModel)
        {
            karaokeViewModel.ChansonSelected = "0";
            return Json(new { karaokeViewModel = RenderRazorViewToString(Constantes.Karaoke, karaokeViewModel) }, JsonRequestBehavior.AllowGet);
        }


        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("ChangeChanson")]
        public ActionResult ChangeChanson(KaraokeViewModel karaokeViewModel)
        {
            return Json(new { karaokeViewModel = RenderRazorViewToString(Constantes.Karaoke, karaokeViewModel) }, JsonRequestBehavior.AllowGet);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("ShowMenuPrincipal")]
        public ActionResult ShowMenuPrincipal()
        {
            return View(Constantes.ShowMenuPrincipal);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("Accueil")]
        public ActionResult Accueil()
        {
            return View(Constantes.Accueil);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [Route("Agenda")]
        public ActionResult Agenda()
        {
            Agenda modelAgenda = new Agenda();
            return View(modelAgenda);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangeMoisMoins1(DateTime DateCurrent)
        {
            Agenda modelAgenda = new Agenda
            {
                DateCurrent = DateCurrent.AddMonths(-1)
            };
            return View(Constantes.Agenda, modelAgenda);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangeMoisPlus1(DateTime DateCurrent)
        {
            Agenda modelAgenda = new Agenda
            {
                DateCurrent = DateCurrent.AddMonths(1)
            };
            return View(Constantes.Agenda, modelAgenda);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Catégories()
        {
            Categories modelCategories = new Categories();
            return View(Constantes.Catégories, modelCategories);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Albums()
        {
            Albums modelAlbums = new Albums();
            return View(Constantes.Albums, modelAlbums);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangePhotos(string id)
        {
            Albums modelAlbums = new Albums
            {
                NumeroAlbumCurrent = Convert.ToInt32(id),
                NumeroPhotoOfAlbumCurrent = 1
            };
            return Json(new { modelAlbums = RenderRazorViewToString(Constantes.Albums, modelAlbums) }, JsonRequestBehavior.AllowGet);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Historique()
        {
            return View(Constantes.Historique);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Activités()
        {
            Activites modelActivites = new Activites();
            return View(Constantes.Activités, modelActivites);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult QuelquesSitesInteressants()
        {
            QuelquesSites modelQuelquesSitesInteressants = new QuelquesSites();
            return View(Constantes.QuelquesSitesInteressants, modelQuelquesSitesInteressants);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult NosCours(int newSelectedIndexTheme = 0)
        {
            NosCours modelNosCours = new NosCours();

            if (newSelectedIndexTheme == -1) { newSelectedIndexTheme = (modelNosCours.AllTitresThemeDistinct.Count() - 1); }
            if (Convert.ToInt32(newSelectedIndexTheme) == modelNosCours.AllTitresThemeDistinct.Count()) { newSelectedIndexTheme = 0; }

            modelNosCours.NewSelectedIndexTheme = newSelectedIndexTheme;
            return View(Constantes.NosCours, modelNosCours);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult PagePersoManager()
        {
            return View(Constantes.PagePersoManager);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Epub_20221112()
        {
            ModelViewEpubFile modelViewEpubFile = new ModelViewEpubFile();
            return View(Constantes.Epub_20221112, modelViewEpubFile);
        }
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ScreenPDFPage()
        {
            ModelBDFile modelBDFile = new ModelBDFile();
            return View(Constantes.ScreenPDFPage, modelBDFile);
        }
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Dico()
        {
            ModelViewDico modelViewDico = new ModelViewDico();
            return View(Constantes.Dico, modelViewDico);
        }
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ReadEpub20042023()
        {
            ModelEpub20042023 modelEpub20042023 = new ModelEpub20042023();
            return View(Constantes.ReadEpub20042023, modelEpub20042023);
        }
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ReadEpub28012024()
        {
            ModelEpub20042023 modelEpub20042023 = new ModelEpub20042023();
            return View(Constantes.ReadEpub28012024, modelEpub20042023);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Mp3()
        {
            Mp3 mp3 = new Mp3();
            return View(Constantes.Mp3, mp3);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult NosCoursTireurSelectionne()
        {
            TableListeTireursData tireurSelectionne = this.GetValueStartsWith<TableListeTireursData>("tireurSelectionne");
            
            if (tireurSelectionne == null)
            {
                return RedirectToAction("NosCoursParTireurLogin", "MainPage");
            }

            SauvegardeInDB(tireurSelectionne);

            NosCoursTireurSelectionneModel nosCoursTireurSelectionneModel = new NosCoursTireurSelectionneModel() 
            { 
                TireurSelectionne = tireurSelectionne
            };            
            
            return View(Constantes.NosCoursTireurSelectionne, nosCoursTireurSelectionneModel);
        }
        private void SauvegardeInDB(TableListeTireursData tireurSelectionne)
        {
            try
            {
                var path = Server.MapPath("/App_Data/tireursLog.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";
                OleDbConnection myConnection = new OleDbConnection(ConnectionString);
                string query = "INSERT INTO TableTireursLogin (TireurLoggé, DateLog) VALUES (?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, myConnection))
                {
                    myConnection.Open();
                    cmd.Parameters.AddWithValue("TireurLoggé", tireurSelectionne.Prenom + " " + tireurSelectionne.Nom);
                    cmd.Parameters.AddWithValue("DateLog", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    cmd.ExecuteNonQuery();
                }

                myConnection.Close();
            }
            catch (Exception)
            {
            }
        }


        private static object Deserialize(string str)
        {
            byte[] bytes = Convert.FromBase64String(str);

            using (MemoryStream stream = new MemoryStream(bytes))
            {
                return new BinaryFormatter().Deserialize(stream);
            }
        }
        private T GetValueStartsWith<T>(string key)
        {
            var lastSessionKey = System.Web.HttpContext.Current.Session.Keys.Cast<string>()
                .LastOrDefault(x => x.StartsWith(key));

            if (string.IsNullOrEmpty(lastSessionKey))
                return default;

            return (T)Deserialize((string)System.Web.HttpContext.Current.Session[lastSessionKey]);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Velo()
        {
            Velo velo = new Velo();
            return View(Constantes.Velo, velo);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Karaoke()
        {
            KaraokeViewModel karaokeViewModel = new KaraokeViewModel();
            return View(Constantes.Karaoke, karaokeViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult LoggingUsers()
        {
            LoggingUsersViewModel loggingUsersViewModel = new LoggingUsersViewModel(Server);
            return View(Constantes.LoggingUsers, loggingUsersViewModel);
        }

        [HttpPost]
        public JsonResult ChargerEpubNew20042023()
        {
            string result = new StreamReader(Request.Files[0].InputStream).ReadToEnd();

            ModelEpub20042023 modelEpub20042023 = new ModelEpub20042023()
            {
                RowsToRead = (ChangeCharactesr(result).Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries)).ToList(),
                TitreLivre = Request.Files[0].FileName
            };

            return Json(new { modelEpub20042023 = RenderRazorViewToString("ReadEpub20042023", modelEpub20042023) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult NosCoursParTireurLoginButtonSuivant(string userNameSelectionne, string passwordSelectionne)
        {
            string[] nomAndPrenom = userNameSelectionne.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);


            string period2026_2027 = "2026-2027";

            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            List<TableListeTireursData>  tireursData = baseDeDonnéesMapper.GetTableListeTireursData(Server, period2026_2027, true);

            TableListeTireursData tireurData = tireursData.FirstOrDefault(x => x.Prenom == nomAndPrenom[0] && x.Nom == nomAndPrenom[1]);

            bool isSuccessful = tireurData.GuidTireur == passwordSelectionne || passwordSelectionne == GuidConstantes.GuidAllAuthorisation.ToString().ToUpper(); 
      
            System.Web.HttpContext.Current.Session.Add("tireurSelectionne", Serialize(new TableListeTireursData()));
            
            if (isSuccessful)
            {
                System.Web.HttpContext.Current.Session.Add("tireurSelectionne", Serialize(tireurData));
            }

            return Json(new { isSuccessful }, JsonRequestBehavior.AllowGet);
        }
        private static string Serialize(object o)
        {
            if (!o.GetType().IsSerializable)
            {
                return null;
            }

            using (MemoryStream stream = new MemoryStream())
            {
                new BinaryFormatter().Serialize(stream, o);
                return Convert.ToBase64String(stream.ToArray());
            }
        }

        

        [HttpPost]
        public JsonResult ChargerEpubNew28012024()
        {
            string result = new StreamReader(Request.Files[0].InputStream).ReadToEnd();

            ModelEpub20042023 modelEpub20042023 = new ModelEpub20042023()
            {
                RowsToRead = (ChangeCharactesr(result).Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries)).ToList(),
                TitreLivre = Request.Files[0].FileName
            };

            return Json(new { rowsToRead = modelEpub20042023.RowsToRead }, JsonRequestBehavior.AllowGet);
        }

        private string ChangeCharactesr(string result)
        {
            return result.Replace("&rsquo;", "'").Replace("&nbsp;", "").Replace("&mdash;", "").Replace("&ndash;", "");
        }

       

        [HttpGet]
        public JsonResult GetAllUrls(ModelBDFile modelBDFile)
        {
            return Json(new { modelBDFile = RenderRazorViewToString("ScreenPDFPage", modelBDFile) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult LoadBD(ModelBDFile modelBDFile)
        {



            string newUrl = "../../DossierExterieurAVS/BD2/" + modelBDFile.ListBD.Where(x => x.NomBD == modelBDFile.BookSelected).FirstOrDefault().BDPathWithoutPath;

            return Json(new { url = newUrl }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Logon()
        {
            ModelLogon modelLogon = new ModelLogon();

#if (DEBUG)
            modelLogon.UserName = "EscrimeTournai";
#endif
            return View(Constantes.Logon, modelLogon);
            //return Json(new { logon = RenderRazorViewToString("Logon", new ModelLogon()) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public  ActionResult LogonControl(ModelLogon model)
        {
            ModelLogonValidator modelLogonValidator = new ModelLogonValidator();
            ValidationResult validationResult = modelLogonValidator.Validate(model);

            if (validationResult.IsValid)
            {
                return View("AdministrationPage", new EscrimeursListe(Server));
            }
            else
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View("Logon", model);
            }

        }

        [HttpPost]
        public Task<ActionResult> TakeAccountTireursOK(string  isNotTakeAccountTireursOK, string period)
        {
            EscrimeursListe escrimeursListe = new EscrimeursListe(Server, period)
            {
                IsNotTakeAccountTireursOK = isNotTakeAccountTireursOK == "true"
            };
            return Task.FromResult<ActionResult>(View("AdministrationPage", escrimeursListe));
        }

        [HttpPost]
        public Task<ActionResult> ChangePeriode(string period)
        {
            EscrimeursListe escrimeursListe = new EscrimeursListe(Server,period)
            {
                Periode = period
            };
            escrimeursListe.ApplicPeriod();
            return Task.FromResult<ActionResult>(View("AdministrationPage", escrimeursListe));

        }
          
       

       
        [HttpGet]
        public Task<ActionResult> SwitchToDossierPhotos(Guid switchToDossierPhotosGuid)
        {
            SwitchToDossierPhotosViewModel switchToDossierPhotosViewModel = new SwitchToDossierPhotosViewModel
            {
                SwitchToDossierPhotosGuid = switchToDossierPhotosGuid
            };                 

            return Task.FromResult<ActionResult>(View("SwitchToDossierPhotos", switchToDossierPhotosViewModel));
        }

        [HttpGet]
        public ActionResult ChangeCurrentSon(string selectedLanguage, string SelectedNameDossier, string SelectedIndexDossier, string SelectedIndexFile)
        {
            string currentLanguageSelected = selectedLanguage + "/" + SelectedNameDossier + "/" + SelectedIndexDossier + "/" + SelectedIndexFile;
            var optForDigitalPopupCookie = new HttpCookie("currentLanguageSelected", currentLanguageSelected)
            {
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.Now.AddYears(1)
            };
            System.Web.HttpContext.Current.Response.Cookies.Add(optForDigitalPopupCookie);

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DownloadExcel(string period)
        {
            EscrimeursListe escrimeursListe = new EscrimeursListe(Server, period)
            {
                Periode = period
            };

            string excelName = $"Rapport_{DateTime.Now:ddMMyyyy}.xlsx";
            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xlsx");

            Excel.Application app = null;
            Excel.Workbook wb = null;
            Excel.Worksheet ws = null;
            try
            {
                app = new Excel.Application { Visible = false, DisplayAlerts = false };
                wb = app.Workbooks.Add();
                ws = (Excel.Worksheet)wb.ActiveSheet;
                ws.Name = ("Rapport_" + DateTime.Now.ToString("ddMMyyyy"));

                string[] headers =
                {
            "Nom", "Prénom", "Date de naissance", "Catégorie",
            "Email 1", "Email 2", "Email 3",
            "Téléphone 1", "Téléphone 2", "Téléphone 3",
            "Fiche signalétique en ordre", "Paiements effectués",
            "Tout est ok", "Achat Chaussette payement en ordre", "Achat Tee-Shirt payement en ordre"
        };

                for (int c = 0; c < headers.Length; c++)
                    ws.Cells[1, c + 1] = headers[c];

                int row = 2;
                foreach (var tireur in escrimeursListe.Membres)
                {
                    var sig = tireur.Signaletique;
                    var pay = tireur.Paiement;

                    ws.Cells[row, 1] = tireur.Nom;
                    ws.Cells[row, 2] = tireur.Prénom;
                    ws.Cells[row, 3] = sig != null ? sig.DateDeNaissance.ToString("dd-MM-yyyy") : "";
                    ws.Cells[row, 4] = sig != null ? sig.Categorie.ToString() : "";
                    ws.Cells[row, 5] = GetAtOrEmpty(sig?.Email, 0);
                    ws.Cells[row, 6] = GetAtOrEmpty(sig?.Email, 1);
                    ws.Cells[row, 7] = GetAtOrEmpty(sig?.Email, 2);
                    ws.Cells[row, 8] = GetAtOrEmpty(sig?.Telephone, 0);
                    ws.Cells[row, 9] = GetAtOrEmpty(sig?.Telephone, 1);
                    ws.Cells[row, 10] = GetAtOrEmpty(sig?.Telephone, 2);
                    ws.Cells[row, 11] = pay == null ? "" : (pay.IsFicheSignaletiqueEnOrdre ? "Y" : "N");
                    ws.Cells[row, 12] = pay?.PaiementsEffectues != null ? string.Join(" ", pay.PaiementsEffectues) : "";
                    ws.Cells[row, 13] = (pay?.IsCotisationEnOrdre == true && pay?.IsFicheSignaletiqueEnOrdre == true && pay?.IsLocationMatérielEnOrdre == true) ? "En ordre" : "";
                    ws.Cells[row, 14] = pay?.IsChaussettesPayéesEnOrdre == true ? "En ordre" : "";
                    ws.Cells[row, 15] = pay?.IsTeeShirtsPayéesEnOrdre == true ? "En ordre" : "";
                    row++;
                }

                ws.Columns.AutoFit();
                wb.SaveAs(tempPath);

                CloseAndReleaseWorkbook(wb);
                wb = null;
                ReleaseCom(ws);
                ws = null;

                byte[] bytes = System.IO.File.ReadAllBytes(tempPath);
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
            finally
            {
                if (wb != null) { wb.Close(false); Marshal.ReleaseComObject(wb); }
                if (app != null) { app.Quit(); Marshal.ReleaseComObject(app); }
                if (ws != null) { Marshal.ReleaseComObject(ws); }
                if (System.IO.File.Exists(tempPath)) System.IO.File.Delete(tempPath);
            }
            //var stream = new MemoryStream();            
            //ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            //using (var package = new ExcelPackage(stream))
            //{
            //    var workSheet = package.Workbook.Worksheets.Add("Rapport_" + DateTime.Now.ToString("ddMMyyyy"));

            //    workSheet.Cells[1, 1].Value = "Nom";
            //    workSheet.Cells[1, 2].Value = "Prénom";
            //    workSheet.Cells[1, 3].Value = "Date de naissance";
            //    workSheet.Cells[1, 4].Value = "Catégorie";
            //    workSheet.Cells[1, 5].Value = "Email 1";
            //    workSheet.Cells[1, 6].Value = "Email 2";
            //    workSheet.Cells[1, 7].Value = "Email 3";
            //    workSheet.Cells[1, 8].Value = "Téléphone 1";
            //    workSheet.Cells[1, 9].Value = "Téléphone 2";
            //    workSheet.Cells[1, 10].Value = "Téléphone 3";
            //    workSheet.Cells[1, 11].Value = "Fiche signalétique en ordre";
            //    workSheet.Cells[1, 12].Value = "Paiements effectués";
            //    workSheet.Cells[1, 13].Value = "Tout est ok";
            //    workSheet.Cells[1, 14].Value = "Achat Chaussette payement en ordre";
            //    workSheet.Cells[1, 15].Value = "Achat Tee-Shirt payement en ordre";

            //    using (ExcelRange Rng = workSheet.Cells[1, 1, 1, 50])
            //    {
                    
            //        Rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //        Rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            //    }

            //    int indexRow = 2;
            //    foreach (var tireur in escrimeursListe.Membres)
            //    {
            //        workSheet.Cells[indexRow, 1].Value = tireur.Nom;
            //        workSheet.Cells[indexRow, 2].Value = tireur.Prénom;

            //        if (tireur.Signaletique != null)
            //        {
            //            workSheet.Cells[indexRow, 3].Value = tireur.Signaletique.DateDeNaissance.ToString("dd-MM-yyyy");
            //            workSheet.Cells[indexRow, 4].Value = tireur.Signaletique.Categorie;
            //            if (tireur.Signaletique.Email.Count > 0) { workSheet.Cells[indexRow, 5].Value = tireur.Signaletique.Email[0]; }
            //            if (tireur.Signaletique.Email.Count > 1) { workSheet.Cells[indexRow, 6].Value = tireur.Signaletique.Email[1]; }
            //            if (tireur.Signaletique.Email.Count > 2) { workSheet.Cells[indexRow, 7].Value = tireur.Signaletique.Email[2]; }
    
            //            if (tireur.Signaletique.Telephone.Count > 0) { workSheet.Cells[indexRow, 8].Value = tireur.Signaletique.Telephone[0]; }
            //            if (tireur.Signaletique.Telephone.Count > 1) { workSheet.Cells[indexRow, 9].Value = tireur.Signaletique.Telephone[1]; }
            //            if (tireur.Signaletique.Telephone.Count > 2) { workSheet.Cells[indexRow, 10].Value = tireur.Signaletique.Telephone[2]; }

            //            workSheet.Cells[indexRow, 11].Value = tireur.Paiement.IsFicheSignaletiqueEnOrdre? "Y":"N";


            //            foreach (string paiement in tireur.Paiement.PaiementsEffectues)
            //            {
            //                workSheet.Cells[indexRow, 12].Value += paiement + ' ';
            //            }

            //            workSheet.Cells[indexRow, 13].Value = tireur.Paiement?.IsCotisationEnOrdre == true && tireur.Paiement?.IsFicheSignaletiqueEnOrdre == true && tireur.Paiement?.IsLocationMatérielEnOrdre == true ? "En ordre" : "";
            //            workSheet.Cells[indexRow, 14].Value = tireur.Paiement?.IsChaussettesPayéesEnOrdre == true ? "En ordre" : "";
            //            workSheet.Cells[indexRow, 15].Value = tireur.Paiement?.IsTeeShirtsPayéesEnOrdre == true ? "En ordre" : "";
            //        }
            //        indexRow++;
            //    }

            //    workSheet.Columns.AutoFit();

            //    package.Save();
            //}
            //stream.Position = 0;
            //string excelName = $"Rapport_{DateTime.Now:ddMMyyyy}.xlsx";

            //return File(stream, "application/octet-stream", excelName);
        }
        private static string GetAtOrEmpty(System.Collections.Generic.IList<string> list, int index)
        {
            return (list != null && index < list.Count) ? (list[index] ?? string.Empty) : string.Empty;
        }

        [HttpGet]
        public ActionResult DownloadCompteParAn(string anneeSelectedInput)

        {
            int targetYear = Convert.ToInt32(anneeSelectedInput);
            string sourcePath = Server.MapPath("/FileToUpload/ExcelCompte/ExportCreateExcel.xlsx");
            string tempExportPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xlsx");
            string excelName = $"Save_Le_{DateTime.Now:ddMMyyyy}_ExportYear_{anneeSelectedInput}.xlsx";

            var excelRows = new List<ClassExcelRow>();

            Excel.Application app = null;
            Excel.Workbooks workbooks = null;
            Excel.Workbook readWb = null;
            Excel.Sheets readSheets = null;
            Excel.Worksheet readWs = null;
            Excel.Range readRange = null;

            Excel.Workbook writeWb = null;
            Excel.Sheets writeSheets = null;
            Excel.Worksheet writeWs = null;
            Excel.Range writeRange = null;
            Excel.Range writeCols = null;

            try
            {
                app = new Excel.Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };
                workbooks = app.Workbooks;

                // 1. Lecture en lecture seule (évite de modifier ExportCreateExcel.xlsx)
                readWb = workbooks.Open(sourcePath, ReadOnly: true);
                readSheets = readWb.Worksheets;
                readWs = (Excel.Worksheet)readSheets[1];
                readRange = readWs.UsedRange;

                int startRow = readRange.Row;
                int endRow = startRow + readRange.Rows.Count - 1;

                for (int iLoop = 3; iLoop <= endRow; iLoop++)
                {
                    excelRows.Add(new ClassExcelRow
                    {
                        OperationDate = GetCellValueDate(GetInteropText(readWs, iLoop, 1)),
                        Destinataire = GetCellValue(GetInteropText(readWs, iLoop, 2)),
                        MontantPositif = GetCellValue(GetInteropText(readWs, iLoop, 3)),
                        MontantNegatif = GetCellValue(GetInteropText(readWs, iLoop, 4)),
                        Motif = GetCellValue(GetInteropText(readWs, iLoop, 5)),
                        Period = GetCellValue(GetInteropText(readWs, iLoop, 6)),
                        EtatDuCompte = GetCellValue(GetInteropText(readWs, iLoop, 7)),
                        DepensesRecettes = GetCellValue(GetInteropText(readWs, iLoop, 8)),
                        Pots = GetCellValue(GetInteropText(readWs, iLoop, 9))
                    });
                }

                // 2. Filtrage par année
                List<ClassExcelRow> excelRowTmp = excelRows
                    .Where(item => item.OperationDate.Year == targetYear)
                    .ToList();

                // 3. Création du classeur d'export
                writeWb = workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                writeSheets = writeWb.Worksheets;
                writeWs = (Excel.Worksheet)writeSheets[1];
                writeWs.Name = "Sheet1";

                string[] headers =
                {
            "Date",
            "Destinataire",
            "MontantPositif",
            "MontantNegatif",
            "Motif",
            "Période",
            "Etat Du compte",
            "Dépenses/Recettes",
            "Pots"
        };

                for (int col = 1; col <= headers.Length; col++)
                {
                    writeWs.Cells[1, col] = headers[col - 1];
                }

                int jLoop = 3;
                for (int iLoop = 0; iLoop < excelRowTmp.Count; iLoop++)
                {
                    var row = excelRowTmp[iLoop];
                    writeWs.Cells[jLoop, 1] = row.OperationDate.ToString("dd-MM-yyyy");
                    writeWs.Cells[jLoop, 2] = row.Destinataire;
                    writeWs.Cells[jLoop, 3] = row.MontantPositif;
                    writeWs.Cells[jLoop, 4] = row.MontantNegatif;
                    writeWs.Cells[jLoop, 5] = row.Motif;
                    writeWs.Cells[jLoop, 6] = row.Period;
                    writeWs.Cells[jLoop, 7] = row.EtatDuCompte;
                    writeWs.Cells[jLoop, 8] = row.DepensesRecettes;
                    writeWs.Cells[jLoop, 9] = row.Pots;
                    jLoop++;
                }

                writeRange = writeWs.Range[writeWs.Cells[1, 1], writeWs.Cells[Math.Max(jLoop - 1, 1), headers.Length]];
                writeCols = writeRange.EntireColumn;
                writeCols.AutoFit();

                writeWb.SaveAs(
                    tempExportPath,
                    Excel.XlFileFormat.xlOpenXMLWorkbook
                );

                CloseAndReleaseWorkbook(writeWb);
                writeWb = null;
                ReleaseCom(writeWs);
                writeWs = null;
                ReleaseCom(writeSheets);
                writeSheets = null;

                byte[] fileBytes = System.IO.File.ReadAllBytes(tempExportPath);
                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    excelName
                );
            }
            finally
            {
                ReleaseCom(writeCols);
                ReleaseCom(writeRange);
                CloseAndReleaseWorkbook(writeWb);
                ReleaseCom(writeWs);
                ReleaseCom(writeSheets);

                ReleaseCom(readRange);
                CloseAndReleaseWorkbook(readWb);
                ReleaseCom(readWs);
                ReleaseCom(readSheets);

                ReleaseCom(workbooks);

                if (app != null)
                {
                    app.Quit();
                    ReleaseCom(app);
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (System.IO.File.Exists(tempExportPath))
                {
                    try { System.IO.File.Delete(tempExportPath); } catch { }
                }
            }          
        }
        private static string GetInteropText(Excel.Worksheet ws, int row, int col)
        {
            Excel.Range cell = null;
            try
            {
                cell = (Excel.Range)ws.Cells[row, col];
                object text = cell.Text;
                return text == null ? string.Empty : text.ToString();
            }
            finally
            {
                ReleaseCom(cell);
            }
        }

        private static void CloseAndReleaseWorkbook(Excel.Workbook wb)
        {
            if (wb != null)
            {
                try { wb.Close(false); } catch { }
                ReleaseCom(wb);
            }
        }

        private static void ReleaseCom(object comObj)
        {
            if (comObj != null && Marshal.IsComObject(comObj))
            {
                Marshal.FinalReleaseComObject(comObj);
            }
        }

        [HttpGet]
        public ActionResult DownloadButtonRapportAnnuel(string anneeSelectedInput)
        {
            string sourcePath = Server.MapPath("/FileToUpload/ExcelCompte/ExportCreateExcel.xlsx");
            string tempExportPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xlsx");
            string excelName = $"Rapport_{DateTime.Now:ddMMyyyy}.xlsx";
            string sheetName = ("Rapport_" + DateTime.Now.ToString("ddMMyyyy"));

            var excelRows = new List<ClassExcelRow>();

            Excel.Application app = null;
            Excel.Workbooks workbooks = null;

            Excel.Workbook readWb = null;
            Excel.Sheets readSheets = null;
            Excel.Worksheet readWs = null;
            Excel.Range readUsedRange = null;

            Excel.Workbook writeWb = null;
            Excel.Sheets writeSheets = null;
            Excel.Worksheet writeWs = null;

            try
            {
                app = new Excel.Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };
                workbooks = app.Workbooks;

                // 1. Lecture du fichier source
                readWb = workbooks.Open(sourcePath, ReadOnly: true);
                readSheets = readWb.Worksheets;
                readWs = (Excel.Worksheet)readSheets[1];
                readUsedRange = readWs.UsedRange;

                int startRow = readUsedRange.Row;
                int rowRun = startRow + readUsedRange.Rows.Count - 1;

                for (int iLoop = 3; iLoop <= rowRun; iLoop++)
                {
                    DateTime operationDate = GetCellValueDate(GetInteropText(readWs, iLoop, 1));
                    if (operationDate.Year.ToString() == anneeSelectedInput)
                    {
                        excelRows.Add(new ClassExcelRow
                        {
                            OperationDate = operationDate,
                            Destinataire = GetCellValue(GetInteropText(readWs, iLoop, 2)),
                            MontantPositif = GetCellValue(GetInteropText(readWs, iLoop, 3)),
                            MontantNegatif = GetCellValue(GetInteropText(readWs, iLoop, 4)),
                            Motif = GetCellValue(GetInteropText(readWs, iLoop, 5)),
                            Period = GetCellValue(GetInteropText(readWs, iLoop, 6)),
                            EtatDuCompte = GetCellValue(GetInteropText(readWs, iLoop, 7)),
                            DepensesRecettes = GetCellValue(GetInteropText(readWs, iLoop, 8)),
                            Pots = GetCellValue(GetInteropText(readWs, iLoop, 9))
                        });
                    }
                }

                // 2. Agrégations comptables
                List<ClassExcelRow> dépenses = excelRows.Where(x => x.DepensesRecettes == "Dépenses").ToList();
                List<ClassExcelRow> recettes = excelRows.Where(x => x.DepensesRecettes == "Recettes").ToList();

                List<ClassExcelRow> etatDuCompteList = excelRows.Where(x => x.Destinataire == "Etat du compte").ToList();
                List<ClassExcelRow> etatDuCompteListOrdered = etatDuCompteList
                    .OrderByDescending(x => x.OperationDate)
                    .ToList();

                List<string> différentsPotsDépenses = dépenses
                    .Select(p => p.Pots)
                    .Distinct()
                    .ToList();

                List<string> différentsPotsRecettes = recettes
                    .Select(p => p.Pots)
                    .Distinct()
                    .ToList();

                decimal totalDépenses = dépenses.Sum(x => Convert.ToDecimal(x.MontantNegatif)) * -1m;
                decimal totalRecettes = recettes.Sum(x => Convert.ToDecimal(x.MontantPositif));
                decimal solde = totalRecettes - totalDépenses;

                // 3. Création du rapport Excel
                writeWb = workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                writeSheets = writeWb.Worksheets;
                writeWs = (Excel.Worksheet)writeSheets[1];
                writeWs.Name = sheetName;

                writeWs.Cells[1, 1] = "Cercle Royal Escrime Tournaisien ASBL";
                writeWs.Cells[2, 1] = "N° d'entreprise 1029.793.570 • IBAN BE77 3750 0065 5942";
                writeWs.Cells[3, 1] = "https://www.cercleroyalescrimetournaisien.be • escrime.tournai@gmail.com";
                writeWs.Cells[4, 1] = "Rue Chèrequefosse (TOU) 14 • 7500 Tournai";
                writeWs.Cells[6, 1] = "Comptes simplifiés de l’année " + anneeSelectedInput;

                SetFont(writeWs, 6, 1, bold: true, underline: true);

                writeWs.Cells[8, 1] = "Dépenses";
                writeWs.Cells[8, 3] = "Solde" + Environment.NewLine + solde;
                SetWrapText(writeWs, 8, 3, true);
                writeWs.Cells[8, 4] = "Recettes";

                writeWs.Cells[9, 1] = "Total";
                writeWs.Cells[9, 2] = totalDépenses;
                writeWs.Cells[9, 4] = "Total";
                writeWs.Cells[9, 5] = totalRecettes;

                int rowIndex = 11;
                foreach (string potForDépense in différentsPotsDépenses)
                {
                    writeWs.Cells[rowIndex, 1] = TransformText(potForDépense);
                    decimal totalPotForDépenses = dépenses
                        .Where(x => x.Pots == potForDépense)
                        .Sum(y => Convert.ToDecimal(y.MontantNegatif));
                    writeWs.Cells[rowIndex, 2] = totalPotForDépenses * -1m;

                    ApplyBoxBorder(writeWs, rowIndex, 1, rowIndex, 1);
                    ApplyBoxBorder(writeWs, rowIndex, 2, rowIndex, 2);
                    SetFont(writeWs, rowIndex, 1, bold: true);
                    SetFont(writeWs, rowIndex, 2, bold: true);

                    rowIndex++;
                }

                rowIndex = 11;
                foreach (string potForRecette in différentsPotsRecettes)
                {
                    writeWs.Cells[rowIndex, 4] = TransformText(potForRecette);
                    SetFont(writeWs, rowIndex, 4, bold: true, size: 8);

                    decimal totalPotForRecettes = recettes
                        .Where(x => x.Pots == potForRecette)
                        .Sum(y => Convert.ToDecimal(y.MontantPositif));
                    writeWs.Cells[rowIndex, 5] = totalPotForRecettes;

                    ApplyBoxBorder(writeWs, rowIndex, 4, rowIndex, 4);
                    ApplyBoxBorder(writeWs, rowIndex, 5, rowIndex, 5);
                    SetFont(writeWs, rowIndex, 5, bold: true);

                    rowIndex++;
                }

                // Annexes
                writeWs.Cells[19, 1] = "Annexes";
                SetFont(writeWs, 19, 1, bold: true, underline: true);

                writeWs.Cells[21, 1] = "1. Résumé des règles d'évaluation";
                writeWs.Cells[23, 1] = "Un bien meuble acheté neuf pour une valeur égale ou supérieure à 450 euros, est évalué à 2/3 du prix d’achat\n les 12 mois suivant l’achat, 1/3 du prix d’achat les 12 mois suivants et est réputé sans valeur 24 mois après l’achat.";
                writeWs.Cells[24, 1] = "Un bien meuble acheté neuf pour une valeur inférieure à 450 euros, un bien acheté d’occasion, le matériel\n d’usure et les biens divers sont réputés sans valeur dès leur réception.";

                SetRowHeight(writeWs, 23, 30);
                SetRowHeight(writeWs, 24, 30);

                writeWs.Cells[26, 1] = "2. Adaptation des règles d'évaluation";
                writeWs.Cells[28, 1] = "néant";
                writeWs.Cells[30, 1] = "3. Informations complémentaires";
                writeWs.Cells[32, 1] = "néant";
                writeWs.Cells[34, 1] = "4. État du patrimoine";

                writeWs.Cells[36, 1] = "AVOIRS";
                writeWs.Cells[36, 3] = "DETTES";
                writeWs.Cells[37, 1] = "Immobilier";
                writeWs.Cells[37, 3] = "Dettes financières";
                writeWs.Cells[38, 1] = "Machines, installation, outillage";
                writeWs.Cells[38, 3] = "Dettes fournisseurs";
                writeWs.Cells[39, 1] = "Mobilier et matériel rouant";
                writeWs.Cells[39, 3] = "Dettes à l’égard des membres";
                writeWs.Cells[40, 1] = "Stock";
                writeWs.Cells[40, 3] = "Dettes fiscales, salariales et soc.";
                writeWs.Cells[41, 1] = "Créances";
                writeWs.Cells[41, 3] = "Autres dettes";
                writeWs.Cells[42, 1] = "Placements de trésorerie";
                writeWs.Cells[43, 1] = "Valeurs disponibles";
                writeWs.Cells[44, 1] = "Autres avoirs";
                writeWs.Cells[45, 1] = "DROITS";
                writeWs.Cells[45, 3] = "ENGAGEMENTS";
                writeWs.Cells[46, 1] = "Subsides promis";
                writeWs.Cells[46, 3] = "Hypothèques et promesses d’hyp.";
                writeWs.Cells[47, 1] = "Dons promis";
                writeWs.Cells[47, 3] = "Garanties données";
                writeWs.Cells[48, 1] = "Autres droits ";
                writeWs.Cells[48, 3] = "Autres engagements";

                writeWs.Cells[37, 2] = "/";
                writeWs.Cells[37, 4] = "/";
                writeWs.Cells[38, 2] = "450";
                writeWs.Cells[38, 4] = "/";
                writeWs.Cells[39, 2] = "/";
                writeWs.Cells[39, 4] = "/";
                writeWs.Cells[40, 2] = "/";
                writeWs.Cells[40, 4] = "/";
                writeWs.Cells[41, 2] = "/";

                string dernierEtatCompte = etatDuCompteListOrdered.FirstOrDefault()?.EtatDuCompte ?? string.Empty;
                writeWs.Cells[42, 2] = anneeSelectedInput == "2025" ? "cpe ING (BE46 3635 4543 0636): 8350" : "";
                writeWs.Cells[43, 2] = string.Concat("c/c ING (BE77 3750 0065 5942): ", anneeSelectedInput == "2025" ? dernierEtatCompte : "");
                writeWs.Cells[46, 2] = anneeSelectedInput == "2025" ? "500" : "";

                SetFont(writeWs, 42, 2, size: 8);
                SetFont(writeWs, 43, 2, size: 8);

                writeWs.Cells[44, 2] = "/";
                writeWs.Cells[47, 2] = "/";
                writeWs.Cells[48, 2] = "/";
                writeWs.Cells[41, 4] = "/";
                writeWs.Cells[46, 4] = "/";
                writeWs.Cells[47, 4] = "/";
                writeWs.Cells[48, 4] = "/";

                writeWs.Cells[50, 1] = "5. Droits et engagements importants qui ne sont pas susceptibles d'être quantifiés";
                writeWs.Cells[52, 1] = "néant";

                for (int iloop = 36; iloop <= 48; iloop++)
                {
                    ApplyBoxBorder(writeWs, iloop, 1, iloop, 1);
                    ApplyBoxBorder(writeWs, iloop, 2, iloop, 2);
                    ApplyBoxBorder(writeWs, iloop, 3, iloop, 3);
                    ApplyBoxBorder(writeWs, iloop, 4, iloop, 4);
                }

                MergeRange(writeWs, 36, 1, 36, 2);
                MergeRange(writeWs, 36, 3, 36, 4);
                MergeRange(writeWs, 45, 1, 45, 2);
                MergeRange(writeWs, 45, 3, 45, 4);

                SetRangeFont(writeWs, 36, 1, 36, 2, bold: true);
                SetRangeFont(writeWs, 36, 3, 36, 4, bold: true);
                SetRangeFont(writeWs, 45, 1, 45, 2, bold: true);
                SetRangeFont(writeWs, 45, 3, 45, 4, bold: true);

                ApplyBoxBorder(writeWs, 8, 1, 8, 2);
                ApplyBoxBorder(writeWs, 8, 3, 9, 3);
                ApplyBoxBorder(writeWs, 8, 4, 8, 5);
                ApplyBoxBorder(writeWs, 9, 1, 9, 1);
                ApplyBoxBorder(writeWs, 9, 2, 9, 2);
                ApplyBoxBorder(writeWs, 9, 4, 9, 4);
                ApplyBoxBorder(writeWs, 9, 5, 9, 5);

                MergeRange(writeWs, 1, 1, 1, 5);
                MergeRange(writeWs, 2, 1, 2, 5);
                MergeRange(writeWs, 3, 1, 3, 5);
                MergeRange(writeWs, 4, 1, 4, 5);
                MergeRange(writeWs, 8, 1, 8, 2);
                MergeRange(writeWs, 8, 4, 8, 5);
                MergeRange(writeWs, 8, 3, 9, 3);

                MergeRange(writeWs, 23, 1, 23, 6);
                MergeRange(writeWs, 24, 1, 24, 6);

                SetRangeWrapAndAutoFit(writeWs, 23, 1, 23, 6);
                SetRangeWrapAndAutoFit(writeWs, 24, 1, 24, 6);

                MergeRange(writeWs, 51, 1, 51, 5);

                SetRangeFont(writeWs, 1, 1, 1, 5, bold: true);
                SetRangeFont(writeWs, 2, 1, 2, 5, bold: true);
                SetRangeFont(writeWs, 3, 1, 3, 5, bold: true);
                SetRangeFont(writeWs, 4, 1, 4, 5, bold: true);

                SetRangeFont(writeWs, 8, 1, 8, 2, bold: true);
                SetRangeFont(writeWs, 8, 4, 8, 5, bold: true);
                SetRangeFont(writeWs, 8, 3, 9, 3, bold: true);
                SetFont(writeWs, 9, 1, bold: true);
                SetFont(writeWs, 9, 2, bold: true);
                SetFont(writeWs, 9, 4, bold: true);
                SetFont(writeWs, 9, 5, bold: true);

                SetRangeAlignCenter(writeWs, 8, 1, 8, 2);
                SetRangeAlignCenter(writeWs, 8, 4, 8, 5);
                SetRangeAlignCenter(writeWs, 8, 3, 9, 3);

                SetAlignCenter(writeWs, 9, 1);
                SetAlignCenter(writeWs, 9, 2);
                SetAlignCenter(writeWs, 9, 4);
                SetAlignCenter(writeWs, 9, 5);

                Excel.Range cols = writeWs.Columns;
                try { cols.AutoFit(); }
                finally { ReleaseCom(cols); }

                writeWb.SaveAs(tempExportPath, Excel.XlFileFormat.xlOpenXMLWorkbook);

                CloseAndReleaseWorkbook(writeWb);
                writeWb = null;
                ReleaseCom(writeWs);
                writeWs = null;
                ReleaseCom(writeSheets);
                writeSheets = null;

                byte[] fileBytes = System.IO.File.ReadAllBytes(tempExportPath);
                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    excelName
                );
            }
            finally
            {
                CloseAndReleaseWorkbook(writeWb);
                ReleaseCom(writeWs);
                ReleaseCom(writeSheets);

                CloseAndReleaseWorkbook(readWb);
                ReleaseCom(readUsedRange);
                ReleaseCom(readWs);
                ReleaseCom(readSheets);

                ReleaseCom(workbooks);

                if (app != null)
                {
                    try { app.Quit(); } catch { }
                    ReleaseCom(app);
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (System.IO.File.Exists(tempExportPath))
                {
                    try { System.IO.File.Delete(tempExportPath); } catch { }
                }
            }

            //#region Get All rows with year input selected
            //List<ClassExcelRow> excelRows = new List<ClassExcelRow>() { };

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            //using (var excelPack = new ExcelPackage())
            //{
            //    using (var stream1 = System.IO.File.OpenRead(Server.MapPath("/FileToUpload/ExcelCompte/ExportCreateExcel.xlsx")))
            //    {
            //        excelPack.Load(stream1);
            //    }

            //    var ws = excelPack.Workbook.Worksheets[0];
            //    var rowRun = ws.Dimension.End.Row;
            //    for (int iLoop = 3; iLoop <= rowRun; iLoop++)
            //    {
            //        DateTime operationDate = GetCellValueDate(ws.Cells[iLoop, 1].Text);
            //        if (operationDate.Year.ToString() == anneeSelectedInput)
            //        {
            //            excelRows.Add(new ClassExcelRow()
            //            {
            //                OperationDate = operationDate,
            //                Destinataire = GetCellValue(ws.Cells[iLoop, 2].Text),
            //                MontantPositif = GetCellValue(ws.Cells[iLoop, 3].Text),
            //                MontantNegatif = GetCellValue(ws.Cells[iLoop, 4].Text),
            //                Motif = GetCellValue(ws.Cells[iLoop, 5].Text),
            //                Period = GetCellValue(ws.Cells[iLoop, 6].Text),
            //                EtatDuCompte = GetCellValue(ws.Cells[iLoop, 7].Text),
            //                DepensesRecettes = GetCellValue(ws.Cells[iLoop, 8].Text),
            //                Pots = GetCellValue(ws.Cells[iLoop, 9].Text),
            //            });
            //        }

            //    }
            //    excelPack.Save();
            //    excelPack.Dispose();
            //}
            //#endregion

            //List<ClassExcelRow> dépenses = excelRows.Where(x => x.DepensesRecettes == "Dépenses").ToList();
            //List<ClassExcelRow> recettes = excelRows.Where(x => x.DepensesRecettes == "Recettes").ToList();

            //List<ClassExcelRow> EtatDuCompteList = excelRows.Where(x => x.Destinataire == "Etat du compte").ToList();
            //List<ClassExcelRow> EtatDuCompteListOrdered = EtatDuCompteList.OrderByDescending(x => x.OperationDate.ToString("yyyy/MM/dd")).ToList();


            //List<string> différentsPotsDépenses = dépenses.GroupBy(x => x.Pots).SelectMany(g => g.Select(p => p.Pots)).Distinct().ToList();
            //List<string> différentsPotsRecettes = recettes.GroupBy(x => x.Pots).SelectMany(g => g.Select(p => p.Pots)).Distinct().ToList();

            //decimal totalDépenses = dépenses.Sum(x => Convert.ToDecimal(x.MontantNegatif));
            //totalDépenses *=  -1;
            //decimal totalRecettes = recettes.Sum(x => Convert.ToDecimal(x.MontantPositif));
            //decimal solde = totalRecettes - totalDépenses;


            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            //var stream = new MemoryStream();
            //var package = new ExcelPackage(stream);
            //var workSheet = package.Workbook.Worksheets.Add("Rapport_" + DateTime.Now.ToString("ddMMyyyy"));
            //workSheet.Cells[1, 1].Value = "Cercle Royal Escrime Tournaisien ASBL";
            //workSheet.Cells[2, 1].Value = "N° d'entreprise 1029.793.570 • IBAN BE77 3750 0065 5942";
            //workSheet.Cells[3, 1].Value = "https://www.cercleroyalescrimetournaisien.be • escrime.tournai@gmail.com";
            //workSheet.Cells[4, 1].Value = "Rue Chèrequefosse (TOU) 14 • 7500 Tournai";
            //workSheet.Cells[6, 1].Value = "Comptes simplifiés de l’année " + anneeSelectedInput;

            //workSheet.Cells[6, 1].Style.Font.UnderLine = true;
            //workSheet.Cells[6, 1].Style.Font.Bold = true;

            //workSheet.Cells[8,1].Value = "Dépenses";
            //workSheet.Cells[8, 3].Value = "Solde" + Environment.NewLine + solde;
            //workSheet.Cells[8,3].Style.WrapText = true;
            //workSheet.Cells[8, 4].Value = "Recettes";

            //workSheet.Cells[9, 1].Value = "Total";
            //workSheet.Cells[9, 2].Value = totalDépenses;
            //workSheet.Cells[9, 4].Value = "Total";
            //workSheet.Cells[9, 5].Value = totalRecettes;

            //int rowIndex = 11;
            //foreach (string potForDépense in différentsPotsDépenses)
            //{
            //    workSheet.Cells[rowIndex, 1].Value = TransformText(potForDépense);
            //    decimal totalPotForDépenses = dépenses.Where(x => x.Pots == potForDépense).Sum(y => Convert.ToDecimal(y.MontantNegatif));
            //    workSheet.Cells[rowIndex, 2].Value = totalPotForDépenses * -1;

            //    ChangeBorderStyle(workSheet, rowIndex, 1, rowIndex, 1);
            //    ChangeBorderStyle(workSheet, rowIndex, 2, rowIndex, 2);

            //    workSheet.Cells[rowIndex, 1].Style.Font.Bold = true;
            //    workSheet.Cells[rowIndex, 2].Style.Font.Bold = true;

            //    rowIndex++;
            //}

            //rowIndex = 11;
            //foreach (string potForRecette in différentsPotsRecettes)
            //{
            //    workSheet.Cells[rowIndex, 4].Value = TransformText(potForRecette);
            //    workSheet.Cells[rowIndex, 4].Style.Font.Size = 8;
            //    decimal totalPotForRecettes = recettes.Where(x => x.Pots == potForRecette).Sum(y => Convert.ToDecimal(y.MontantPositif));
            //    workSheet.Cells[rowIndex, 5].Value = totalPotForRecettes;

            //    ChangeBorderStyle(workSheet, rowIndex, 4, rowIndex, 4);
            //    ChangeBorderStyle(workSheet, rowIndex, 5, rowIndex, 5);

            //    workSheet.Cells[rowIndex, 4].Style.Font.Bold = true;
            //    workSheet.Cells[rowIndex, 5].Style.Font.Bold = true;

            //    rowIndex++;
            //}

            //workSheet.Cells[19, 1].Value = "Annexes";
            //workSheet.Cells[19, 1].Style.Font.UnderLine = true;
            //workSheet.Cells[19, 1].Style.Font.Bold = true;

            //workSheet.Cells[21, 1].Value = "1. Résumé des règles d'évaluation";
            //workSheet.Cells[23, 1].Value = "Un bien meuble acheté neuf pour une valeur égale ou supérieure à 450 euros, est évalué à 2/3 du prix d’achat\n les 12 mois suivant l’achat, 1/3 du prix d’achat les 12 mois suivants et est réputé sans valeur 24 mois après l’achat.";
            //workSheet.Cells[24, 1].Value = "Un bien meuble acheté neuf pour une valeur inférieure à 450 euros, un bien acheté d’occasion, le matériel\n d’usure et les biens divers sont réputés sans valeur dès leur réception.";

            //workSheet.Row(23).Height = 30;
            //workSheet.Row(24).Height = 30;

            //workSheet.Cells[26, 1].Value = "2. Adaptation des règles d'évaluation";
            //workSheet.Cells[28, 1].Value = "néant";
            //workSheet.Cells[30, 1].Value = "3. Informations complémentaires";
            //workSheet.Cells[32, 1].Value = "néant";
            //workSheet.Cells[34, 1].Value = "4. État du patrimoine";

            //workSheet.Cells[36, 1].Value = "AVOIRS";
            //workSheet.Cells[36, 3].Value = "DETTES";
            //workSheet.Cells[37, 1].Value = "Immobilier";
            //workSheet.Cells[37, 3].Value = "Dettes financières";
            //workSheet.Cells[38, 1].Value = "Machines, installation, outillage";
            //workSheet.Cells[38, 3].Value = "Dettes fournisseurs";
            //workSheet.Cells[39, 1].Value = "Mobilier et matériel rouant";
            //workSheet.Cells[39, 3].Value = "Dettes à l’égard des membres";
            //workSheet.Cells[40, 1].Value = "Stock";
            //workSheet.Cells[40, 3].Value = "Dettes fiscales, salariales et soc.";
            //workSheet.Cells[41, 1].Value = "Créances";
            //workSheet.Cells[41, 3].Value = "Autres dettes";
            //workSheet.Cells[42, 1].Value = "Placements de trésorerie";
            //workSheet.Cells[43, 1].Value = "Valeurs disponibles";
            //workSheet.Cells[44, 1].Value = "Autres avoirs";
            //workSheet.Cells[45, 1].Value = "DROITS";
            //workSheet.Cells[45, 3].Value = "ENGAGEMENTS";
            //workSheet.Cells[46, 1].Value = "Subsides promis";
            //workSheet.Cells[46, 3].Value = "Hypothèques et promesses d’hyp.";
            //workSheet.Cells[47, 1].Value = "Dons promis";
            //workSheet.Cells[47, 3].Value = "Garanties données";
            //workSheet.Cells[48, 1].Value = "Autres droits ";
            //workSheet.Cells[48, 3].Value = "Autres engagements";

            //workSheet.Cells[37, 2].Value = "/";
            //workSheet.Cells[37, 4].Value = "/";
            //workSheet.Cells[38, 2].Value = "450";
            //workSheet.Cells[38, 4].Value = "/";
            //workSheet.Cells[39, 2].Value = "/";
            //workSheet.Cells[39, 4].Value = "/";
            //workSheet.Cells[40, 2].Value = "/";
            //workSheet.Cells[40, 4].Value = "/";
            //workSheet.Cells[41, 2].Value = "/";
            //workSheet.Cells[42, 2].Value = anneeSelectedInput == "2025" ? "cpe ING (BE46 3635 4543 0636): 8350" : "";
            ////workSheet.Cells[43, 2].Value = anneeSelectedInput == "2025" ? "cpe CPH (BE43 1710 0670 3001): 4145" : "";
            //workSheet.Cells[43, 2].Value = string.Concat("c/c ING (BE77 3750 0065 5942): " , anneeSelectedInput == "2025" ? EtatDuCompteListOrdered.FirstOrDefault().EtatDuCompte : "");
            //workSheet.Cells[46, 2].Value = anneeSelectedInput == "2025" ? "500" : "";

            //workSheet.Cells[42, 2].Style.Font.Size = 8;
            //workSheet.Cells[43, 2].Style.Font.Size = 8;
            //workSheet.Cells[43, 2].Style.Font.Size = 8;

            //workSheet.Cells[44, 2].Value = "/";
            //workSheet.Cells[47, 2].Value = "/";
            //workSheet.Cells[48, 2].Value = "/";
            //workSheet.Cells[41, 4].Value = "/";
            //workSheet.Cells[46, 4].Value = "/";
            //workSheet.Cells[47, 4].Value = "/";
            //workSheet.Cells[48, 4].Value = "/";

            //workSheet.Cells[50, 1].Value = "5. Droits et engagements importants qui ne sont pas susceptibles d'être quantifiés";
            //workSheet.Cells[52, 1].Value = "néant";

            //for (int iloop = 36; iloop <= 48; iloop++)
            //{
            //    ChangeBorderStyle(workSheet, iloop, 1, iloop, 1);
            //    ChangeBorderStyle(workSheet, iloop, 2, iloop, 2);
            //    ChangeBorderStyle(workSheet, iloop, 3, iloop, 3);
            //    ChangeBorderStyle(workSheet, iloop, 4, iloop, 4);
            //}

            //workSheet.Cells[36, 1, 36, 2].Merge = true;
            //workSheet.Cells[36, 3, 36, 4].Merge = true;
            //workSheet.Cells[45, 1, 45, 2].Merge = true;
            //workSheet.Cells[45, 3, 45, 4].Merge = true;

            //workSheet.Cells[36, 1, 36, 2].Style.Font.Bold = true;
            //workSheet.Cells[36, 3, 36, 4].Style.Font.Bold = true;
            //workSheet.Cells[45, 1, 45, 2].Style.Font.Bold = true;
            //workSheet.Cells[45, 3, 45, 4].Style.Font.Bold = true;

            //ChangeBorderStyle(workSheet, 8, 1,8,2);
            //ChangeBorderStyle(workSheet, 8, 3,9,3);
            //ChangeBorderStyle(workSheet, 8, 4,8,5);
            //ChangeBorderStyle(workSheet, 9, 1,9,1);
            //ChangeBorderStyle(workSheet, 9, 2,9,2);
            //ChangeBorderStyle(workSheet, 9, 4,9,4);
            //ChangeBorderStyle(workSheet, 9, 5,9,5);


            //workSheet.Cells[1, 1, 1, 5].Merge = true;
            //workSheet.Cells[2, 1, 2, 5].Merge = true;
            //workSheet.Cells[3, 1, 3, 5].Merge = true;
            //workSheet.Cells[4, 1, 4, 5].Merge = true;
            //workSheet.Cells[8, 1, 8, 2].Merge = true;
            //workSheet.Cells[8, 4, 8, 5].Merge = true;
            //workSheet.Cells[8, 3, 9, 3].Merge = true;

            //workSheet.Cells[23, 1, 23, 6].Merge = true;
            //workSheet.Cells[24, 1, 24, 6].Merge = true;

            //var range = workSheet.Cells[23, 1, 23, 6];
            //range.Style.WrapText = true;
            //range.AutoFitColumns();

            //range = workSheet.Cells[24, 1, 24, 6];
            //range.Style.WrapText = true;
            //range.AutoFitColumns();

            //workSheet.Cells[51, 1,51,5].Merge = true;

            //workSheet.Cells[1, 1, 1, 5].Style.Font.Bold = true;
            //workSheet.Cells[2, 1, 2, 5].Style.Font.Bold = true;
            //workSheet.Cells[3, 1, 3, 5].Style.Font.Bold = true;
            //workSheet.Cells[4, 1, 4, 5].Style.Font.Bold = true;

            //workSheet.Cells[8, 1, 8, 2].Style.Font.Bold = true;
            //workSheet.Cells[8, 4, 8, 5].Style.Font.Bold = true;
            //workSheet.Cells[8, 3, 9, 3].Style.Font.Bold = true;
            //workSheet.Cells[9, 1].Style.Font.Bold = true;
            //workSheet.Cells[9, 2].Style.Font.Bold = true;
            //workSheet.Cells[9, 4].Style.Font.Bold = true;
            //workSheet.Cells[9, 5].Style.Font.Bold = true;

            //workSheet.Cells[8, 1, 8, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //workSheet.Cells[8, 4, 8, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //workSheet.Cells[8, 3, 9, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            //workSheet.Cells[9, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //workSheet.Cells[9, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //workSheet.Cells[9, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            //workSheet.Cells[9, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            //workSheet.Columns.AutoFit();
            //package.Save();

            //stream.Position = 0;
            //string excelName = $"Rapport_{DateTime.Now:ddMMyyyy}.xlsx";

            //return File(stream, "application/octet-stream", excelName);
        }
     

        private static void MergeRange(Excel.Worksheet ws, int r1, int c1, int r2, int c2)
        {
            Excel.Range rng = null;
            try
            {
                rng = ws.Range[ws.Cells[r1, c1], ws.Cells[r2, c2]];
                rng.Merge(Type.Missing);
            }
            finally { ReleaseCom(rng); }
        }

        private static void ApplyBoxBorder(Excel.Worksheet ws, int r1, int c1, int r2, int c2)
        {
            Excel.Range rng = null;
            try
            {
                rng = ws.Range[ws.Cells[r1, c1], ws.Cells[r2, c2]];
                rng.BorderAround(
                    Excel.XlLineStyle.xlContinuous,
                    Excel.XlBorderWeight.xlThin,
                    Excel.XlColorIndex.xlColorIndexAutomatic
                );
            }
            finally { ReleaseCom(rng); }
        }

        private static void SetFont(Excel.Worksheet ws, int r, int c, bool? bold = null, bool? underline = null, double? size = null)
        {
            SetRangeFont(ws, r, c, r, c, bold, underline, size);
        }

        private static void SetRangeFont(Excel.Worksheet ws, int r1, int c1, int r2, int c2, bool? bold = null, bool? underline = null, double? size = null)
        {
            Excel.Range rng = null;
            Excel.Font font = null;
            try
            {
                rng = ws.Range[ws.Cells[r1, c1], ws.Cells[r2, c2]];
                font = rng.Font;
                if (bold.HasValue) font.Bold = bold.Value;
                if (underline.HasValue) font.Underline = underline.Value;
                if (size.HasValue) font.Size = size.Value;
            }
            finally
            {
                ReleaseCom(font);
                ReleaseCom(rng);
            }
        }

        private static void SetWrapText(Excel.Worksheet ws, int r, int c, bool wrap)
        {
            Excel.Range rng = null;
            try
            {
                rng = ws.Range[ws.Cells[r, c], ws.Cells[r, c]];
                rng.WrapText = wrap;
            }
            finally { ReleaseCom(rng); }
        }

        private static void SetRangeWrapAndAutoFit(Excel.Worksheet ws, int r1, int c1, int r2, int c2)
        {
            Excel.Range rng = null;
            Excel.Range cols = null;
            try
            {
                rng = ws.Range[ws.Cells[r1, c1], ws.Cells[r2, c2]];
                rng.WrapText = true;
                cols = rng.EntireColumn;
                cols.AutoFit();
            }
            finally
            {
                ReleaseCom(cols);
                ReleaseCom(rng);
            }
        }

        private static void SetAlignCenter(Excel.Worksheet ws, int r, int c)
        {
            SetRangeAlignCenter(ws, r, c, r, c);
        }

        private static void SetRangeAlignCenter(Excel.Worksheet ws, int r1, int c1, int r2, int c2)
        {
            Excel.Range rng = null;
            try
            {
                rng = ws.Range[ws.Cells[r1, c1], ws.Cells[r2, c2]];
                rng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                rng.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            }
            finally { ReleaseCom(rng); }
        }

        private static void SetRowHeight(Excel.Worksheet ws, int row, double height)
        {
            Excel.Range rng = null;
            try
            {
                rng = (Excel.Range)ws.Rows[row];
                rng.RowHeight = height;
            }
            finally { ReleaseCom(rng); }
        }

        
       


        private string TransformText(string pot)
        {
            switch (pot)
            {
                case "Marchandises":
                    return "Achat de matériels";
                case "Autres dépenses":
                    return "Autres dépenses";
                case "Ligue":
                    return "Paiement des licences à la Fédération";
                case "asbl":
                    return "Frais de publication asbl";
                case "Assurance":
                    return "Assurance Protection juridique";
                case "Site":
                    return "Frais Site web";
                case "Salle":
                    return "Location Salle";
                case "VenteMatériel":
                    return "Vente Matériel (teeshirts, chaussettes, gant, pantalon)";
                case "Cotisations":
                    return "Cotisations";
                case "LocationMatériel":
                    return "Location Matériel";
                case "Autres recettes":
                    return "Autres recettes";
                case "Subsides":
                    return "Subsides";
                default:
                    return "";
            }
        }

        //private void ChangeBorderStyle(ExcelWorksheet workSheet, int v1, int v2, int v3, int v4)
        //{
        //    workSheet.Cells[v1, v2, v3, v4].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //    workSheet.Cells[v1, v2, v3, v4].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //    workSheet.Cells[v1, v2, v3, v4].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //    workSheet.Cells[v1, v2, v3, v4].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //}

        private string GetCellValue(object cellValue)
        {
            if (cellValue != null)
            {
                return Convert.ToString(cellValue);
            }
            else
            {
                return string.Empty;
            }            
        }
        private DateTime GetCellValueDate(object cellValue)
        {
            if (cellValue != null)
            {
                return Convert.ToDateTime(cellValue);
            }
            else
            {
                return DateTime.MinValue;
            }
        }
        #region renderRazorView
        private string RenderRazorViewToString(string viewName, object model)
        {
            return RenderRazorViewToString(viewName, model, string.Empty);
        }
        private string RenderRazorViewToString(string viewName, object model, string Prefix)
        {
            var viewDataForPrefix = new ViewDataDictionary
            {
                TemplateInfo = new TemplateInfo { HtmlFieldPrefix = Prefix }
            };
            return RenderRazorViewToString(viewName, model, viewDataForPrefix);
        }
        private string RenderRazorViewToString(string viewName, object model, ViewDataDictionary ViewdataDictionary)
        {
            ViewData = ViewdataDictionary;
            ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }

       
        #endregion
    }

    public class ClassExcelRow
    {
        public DateTime OperationDate { get; set; }
        public string Destinataire { get; set; }
        public string MontantPositif { get; set; }
        public string MontantNegatif { get; set; }
        public string Motif { get; set; }
        public string Period { get; set; }
        public string EtatDuCompte { get; set; }
        public string DepensesRecettes { get; set; }
        public string Pots { get; set; }
    }
}