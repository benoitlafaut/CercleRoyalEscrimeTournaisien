using CercleRoyalEscrimeTournaisien.ClassPublic;
using CercleRoyalEscrimeTournaisien.Mappers;
using CercleRoyalEscrimeTournaisien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using static CercleRoyalEscrimeTournaisien.IndexTireurConstantes;

namespace CercleRoyalEscrimeTournaisien
{
    [RoutePrefix("Poules")]
    public class PoulesController : Controller
    {

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Poules()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.MenuPrincipal;
            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AjouterTireurAUnePoule()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AddTireurs;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ModifierLesDatasDUnTireur(string guid)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.ModifierLesDatasDUnTireur;
            poulesViewModel.GuidTireurSelected = guid;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AjouterUnNewComer()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AjouterUnNewComer;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ModifierUnTireur(string guidTireurSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.ModifierUnTireur;
            poulesViewModel.GuidTireurSelected = guidTireurSelected;

            TableListeTireursData tireurData;
            if (guidTireurSelected != null)
            {
                tireurData = poulesViewModel.TableTireursPourconstruireLesPoules.FirstOrDefault(x => x.GuidTireur == guidTireurSelected.ToUpper());
            }
            else
            {
                guidTireurSelected = poulesViewModel.TableTireursPourconstruireLesPoules.First().GuidTireur;
                tireurData = poulesViewModel.TableTireursPourconstruireLesPoules.FirstOrDefault(x => x.GuidTireur == guidTireurSelected.ToUpper());
            }

            poulesViewModel.NewComerBirthDate = tireurData.Birthdate;
            poulesViewModel.TireurSelected = guidTireurSelected;
            poulesViewModel.NewComerDayMercrediSelected = tireurData.DayMercredi;
            poulesViewModel.NewComerDayVendrediSelected = tireurData.DayVendredi;
            poulesViewModel.NewComerDayDimancheSelected = tireurData.DayDimanche;


            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AfficherLesPoules()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesPoules;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AfficherLesEliminationsDirectes()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesEliminationsDirectes;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangePoule(string pouleSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AddTireurs;
            poulesViewModel.PouleSelected = pouleSelected;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangePoulePourAjouterScore(string pouleSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AjouterScoreAUnePoule;
            poulesViewModel.PouleSelected = pouleSelected;

            return View(Constantes.Poules, poulesViewModel);
        }

       

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AfficherLesLecons(string armeSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesLecons;
            poulesViewModel.ArmeSelected = armeSelected;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult PrendreLesPresences()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.PrendreLesPresences;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [HttpPost]
        public JsonResult AjouterUneLeconACeTireur(MyRequestToAjouterUneLeçonACeTireur myRequestToAjouterUneLeçonACeTireur)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesLecons;

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQuery = "UPDATE TableDesLecons"
                + " SET NombreDeLeconsDejaRecues = ?"
                + " where GuidTireur = ? and ArmeSelected = ?";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("?", myRequestToAjouterUneLeçonACeTireur.NombreDeLeconsDejaRecues + 1);
                    cmd.Parameters.AddWithValue("?", myRequestToAjouterUneLeçonACeTireur.GuidTireur);
                    cmd.Parameters.AddWithValue("?", myRequestToAjouterUneLeçonACeTireur.ArmeSelected);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new
            { 
            }, JsonRequestBehavior.AllowGet);

        }
        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ShowDirectlyScore(string pouleSelected, string tireur1Guid, string tireur2Guid)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AjouterScoreAUnePoule;
            poulesViewModel.PouleSelected = pouleSelected;
            poulesViewModel.Tireur1Selected = tireur1Guid;
            poulesViewModel.Tireur2Selected = tireur2Guid;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangePoulePourShowEliminationsDirectes(string pouleSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesEliminationsDirectes;
            poulesViewModel.PouleSelected = pouleSelected;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangeRoundPourShowEliminationsDirectes(string roundSelected, string pouleSelected)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesEliminationsDirectes;
            poulesViewModel.PouleSelected = pouleSelected;
            poulesViewModel.RoundSelected = roundSelected;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult CalculerLeRoundSuivant(string roundSelected, string pouleSelected, string dateDuJourWithoutDay)
        {
            string roundSuivant = GetRoundSuivant(roundSelected);

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            List<ClassScoreEliminationsDirectes> scores = poulesViewModel.GetOrdreDesMatchs(poulesViewModel.ScoresEliminitationsDirectesList.Where(x => x.PouleSelected == pouleSelected && x.Round == roundSelected).ToList());

            int nombreDePlaces = CalculerNombreDePlaces(scores.Count);
            int nombreDeMatchs = nombreDePlaces / 2;

            List<ClassScoreEliminationsDirectes> newScores = new List<ClassScoreEliminationsDirectes>() { };

            for (int i = 0; i < scores.Count; i += 2)
            {
                newScores.Add(new ClassScoreEliminationsDirectes()
                {
                    Round = roundSuivant,
                    PouleSelected = pouleSelected,
                    DateDeLaPoule = dateDuJourWithoutDay,
                    Tireur1Guid = scores[i].ScoreDuTireur1 > scores[i].ScoreDuTireur2 ? scores[i].Tireur1Guid : scores[i].Tireur2Guid,
                    Tireur1Name = scores[i].ScoreDuTireur1 > scores[i].ScoreDuTireur2 ? scores[i].Tireur1Name : scores[i].Tireur2Name,
                    IndexTireur1 = scores[i].ScoreDuTireur1 > scores[i].ScoreDuTireur2 ? scores[i].IndexTireur1 : scores[i].IndexTireur2,
                    Tireur2Guid = scores[i + 1].ScoreDuTireur1 > scores[i + 1].ScoreDuTireur2 ? scores[i + 1].Tireur1Guid : scores[i + 1].Tireur2Guid,
                    Tireur2Name = scores[i + 1].ScoreDuTireur1 > scores[i + 1].ScoreDuTireur2 ? scores[i + 1].Tireur1Name : scores[i + 1].Tireur2Name,
                    IndexTireur2 = scores[i + 1].ScoreDuTireur1 > scores[i + 1].ScoreDuTireur2 ? scores[i + 1].IndexTireur1 : scores[i + 1].IndexTireur2,
                });
            }


            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            foreach (var score in newScores)
            {

                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();

                    string mySelectQuery2 = "INSERT INTO TableRésultatsDesEliminationsDirectes " +
                       "(Poule, Tireur1Guid,Tireur2Guid,DateDeLaPoule," +
                       "ScoreDuTireur1,ScoreDuTireur2, Round, IndexTireur1, IndexTireur2, tireur1Name,tireur2Name,ScoreDejaIntroduit) " +
                       "Values (@param1, @param2,@param3,@param4,@param7,@param8,@param9,@param10,@param11,@param12,@param13,@param14)";


                    using (var cmd = new OleDbCommand(mySelectQuery2, conn))
                    {
                        cmd.Parameters.AddWithValue("@param1", pouleSelected);
                        cmd.Parameters.AddWithValue("@param2", score.Tireur1Guid.ToString().TrimEnd());
                        cmd.Parameters.AddWithValue("@param3", score.Tireur2Guid.ToString().TrimEnd());
                        cmd.Parameters.AddWithValue("@param4", dateDuJourWithoutDay);
                        cmd.Parameters.AddWithValue("@param7", 0);
                        cmd.Parameters.AddWithValue("@param8", 0);
                        cmd.Parameters.AddWithValue("@param9", score.Round);
                        cmd.Parameters.AddWithValue("@param10", score.IndexTireur1);
                        cmd.Parameters.AddWithValue("@param11", score.IndexTireur2);
                        cmd.Parameters.AddWithValue("@param12", score.Tireur1Name);
                        cmd.Parameters.AddWithValue("@param13", score.Tireur2Name);
                        cmd.Parameters.AddWithValue("@param14", "0");

                        using (var reader = cmd.ExecuteReader())
                        {
                        }
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("Poules", "Poules") });
        }

        private string GetRoundSuivant(string roundSelected)
        {
            switch (roundSelected)
            {
                case "1/16":
                    return "1/8";
                case "1/8":
                    return "1/4";
                case "1/4":
                    return "1/2";
                case "1/2":
                    return "Finale";
                default:
                    return "";
            }
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AjouterDesScores()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AjouterScoreAUnePoule;

            return View(Constantes.Poules, poulesViewModel);
        }

        [HttpPost]
        public ActionResult ConstruireLesPoules(ConstruireLesPoulesInput construireLesPoulesInput)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQueryDelete2 = @" DELETE FROM TableDesTireursPourUnePouleDuJour WHERE DateDeLaPoule = @t1 and Poule = @t2";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryDelete2, conn))
                {
                    cmd.Parameters.AddWithValue("@t1", poulesViewModel.DateDuJourWithoutDayLabel);
                    cmd.Parameters.AddWithValue("@t2", construireLesPoulesInput.PouleSelected);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }


            foreach (var tireur in construireLesPoulesInput.ids)
            {
                string tireurName = poulesViewModel.ListTireurs.FirstOrDefault(x => x.Key.ToString().ToUpper() == tireur).Value;

                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();

                    string mySelectQuery = "INSERT INTO TableDesTireursPourUnePouleDuJour (DateDeLaPoule, Poule, Tireur) Values ('" + poulesViewModel.DateDuJourWithoutDayLabel + "','" + construireLesPoulesInput.PouleSelected + "','" + tireurName + "')";

                    using (var cmd = new OleDbCommand(mySelectQuery, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {

                        }
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { ok = true, redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        [HttpGet]
        public ActionResult GoToPouleForOneTireur(string guidTireur)
        {
            string period2026_2027 = "2026-2027";

            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(Server, period2026_2027, true);
            TableListeTireursData tireur = tableTireurs.FirstOrDefault(x => x.GuidTireur == guidTireur);
            
            if (tireur == null)
            {
                PoulesViewModel poulesViewModelNull = new PoulesViewModel(Server)
                {
                    ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesDatesPrecedentes,
                };
                return View(Constantes.Poules, poulesViewModelNull);
            }

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server)
            {
                ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesDatesPrecedentes,
                TireurSelected = tireur.GuidTireur
            };

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult AfficherLesDatesPrecedentes()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesDatesPrecedentes;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ResetDates()
        {
            PoulesViewModel poulesViewModelTmp = new PoulesViewModel(Server);
            poulesViewModelTmp.InitSession();

            System.Web.HttpContext.Current.Session.Remove("IsOtherDateThanDateDuJour");
            System.Web.HttpContext.Current.Session.Remove("OtherDate");

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.ScreenIndex = ClassEnumScreen.EnumScreen.AfficherLesPoules;

            return View(Constantes.Poules, poulesViewModel);
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult ChangeDateDeLaPoule(string dateDeLaPouleSelected)
        {
            PoulesViewModel poulesViewModelTmp = new PoulesViewModel(Server);
            poulesViewModelTmp.InitSession();

            System.Web.HttpContext.Current.Session.Add("IsOtherDateThanDateDuJour", "true");
            System.Web.HttpContext.Current.Session.Add("OtherDate", dateDeLaPouleSelected);
            return RedirectToAction("AfficherLesPoules", "Poules");
        }

        [HttpPost]
        public ActionResult AddTireursSelectedToPoule(MyRequestToSaveInPoule myRequestToSaveInPoule)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            int index = int.Parse(myRequestToSaveInPoule.PouleSelected);
            string pouleSelected = poulesViewModel.PoulesList[index].Poule;
            List<string> tireursSelected = myRequestToSaveInPoule.TireursSelected;

            foreach (string tireur in tireursSelected)
            {
                string tireurName = poulesViewModel.ListTireurs.FirstOrDefault(x => x.Key.ToString() == tireur).Value;

                if (!ExistsRecord(poulesViewModel.DateDuJourWithoutDayLabel, pouleSelected, tireur))
                {
                    using (var conn = new OleDbConnection(ConnectionString))
                    {
                        conn.Open();

                        string mySelectQuery = "INSERT INTO TableDesTireursPourUnePouleDuJour (DateDeLaPoule, Poule, Tireur) Values ('" + poulesViewModel.DateDuJourWithoutDayLabel + "','" + pouleSelected + "','" + tireurName + "')";

                        using (var cmd = new OleDbCommand(mySelectQuery, conn))
                        {
                            using (var reader = cmd.ExecuteReader())
                            {

                            }
                        }
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [HttpPost]
        public ActionResult EnregistrerNombreDeTouches(MyRequestToEnregistrerNombreDeTouches myRequestToEnregistrerNombreDeTouches)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string pouleSelected = myRequestToEnregistrerNombreDeTouches.PouleSelected;

            string mySelectQuery = "UPDATE TableListeDesPoules"
                + " SET NombreDeTouchesMax = ?"
                + " where Poule = ? and EpoqueDUtilisationPoule = 2";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {

                    cmd.Parameters.AddWithValue("?", myRequestToEnregistrerNombreDeTouches.nombreDeTouchesChangees);
                    cmd.Parameters.AddWithValue("?", pouleSelected);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AjouterDesScores", "Poules") });
        }

        [HttpPost]
        public ActionResult AddUnNewComerToDB(MyRequestToAddUnNewComerToDB myRequestAddUnNewComerToDB)
        {
            string period2026_2027 = "2026-2027";

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string newComerGuidTireur = myRequestAddUnNewComerToDB.NewComerGuidTireur.ToUpper();
            string newComerPrenom = myRequestAddUnNewComerToDB.NewComerPrenom;
            string newComerNom = myRequestAddUnNewComerToDB.NewComerNom;
            string newComerBirthDate = myRequestAddUnNewComerToDB.NewComerBirthDate;
            string newComerDayMercrediSelected = myRequestAddUnNewComerToDB.NewComerDayMercrediSelected;
            string newComerDayVendrediSelected = myRequestAddUnNewComerToDB.NewComerDayVendrediSelected;
            string newComerDayDimancheSelected = myRequestAddUnNewComerToDB.NewComerDayDimancheSelected;

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                string mySelectQuery = "INSERT INTO TableListeTireursData (Periode, GuidTireur, Prenom, Nom, Birthdate)" +
                    "Values ('" + period2026_2027
                    + "','" + newComerGuidTireur
                    + "','" + newComerPrenom
                    + "','" + newComerNom
                    + "','" + newComerBirthDate
                    + "')";

                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                string mySelectQuery = "INSERT INTO TableJourDesPoules (GuidTireur, DayMercredi, DayVendredi, DayDimanche)" +
                    "Values ('" + newComerGuidTireur
                    + "','" + newComerDayMercrediSelected
                    + "','" + newComerDayVendrediSelected
                    + "','" + newComerDayDimancheSelected
                    + "')";

                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                string mySelectQuery = "INSERT INTO TableDesLecons (GuidTireur,ArmeSelected)" +
                    "Values ('" + newComerGuidTireur                   
                    + "','Fleuret')";

                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }

                mySelectQuery = "INSERT INTO TableDesLecons (GuidTireur,ArmeSelected)" +
                    "Values ('" + newComerGuidTireur
                    + "','Epée')";

                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }

                mySelectQuery = "INSERT INTO TableDesLecons (GuidTireur,ArmeSelected)" +
                    "Values ('" + newComerGuidTireur
                    + "','Sabre')";

                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [HttpPost]
        public ActionResult ConstruireLesLecons(string period)
        {
            string period2026_2027 = "2026-2027";

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(Server, period2026_2027,true);

            List<string> tireursList =  poulesViewModel.PoulesDuJourList.Select(x=>x.Tireur).ToList();
            List<string> guidTireurList = new List<string>() { };

            foreach (string tireur in tireursList)
            {
                String guid = tableTireurs.FirstOrDefault(x => x.Prenom + " " + x.Nom == tireur).GuidTireur;
                
                guidTireurList.Add(guid);
            }

            System.Web.HttpContext.Current.Session.Remove("ConstruireLesLecons");
            System.Web.HttpContext.Current.Session.Add("ConstruireLesLecons", guidTireurList);

            return Json(new { redirectUrl = Url.Action("AfficherLesLecons", "Poules") });
        }

        private void NettoyerObj(object obj)
        {
            var props = obj.GetType().GetProperties();

            foreach (var prop in props)
            {
                // On ne traite que les strings
                if (prop.PropertyType == typeof(string))
                {
                    var value = (string)prop.GetValue(obj);

                    if (value == null)
                    {
                        prop.SetValue(obj, "");
                    }
                }
            }
        }

        [HttpPost]
        public JsonResult ModifierLesDatasDUnTireur(TableListeTireursData tableListeTireursData)
        {
            NettoyerObj(tableListeTireursData);

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQuery = "UPDATE TableListeTireursData"
                + " SET Prenom = ?,Nom = ?,Birthdate = ?,EmailPropre = ?,EmailPere = ?,EmailMere = ?,NomPere = ?,"
                + "NomMere = ?,TelephonePropre = ?,TelephoneMere = ?,TelephonePere = ?,FicheSignaletiqueUrl = ?,"
                + "IsCotisationAnnuelle = ?,IsCotisationCarte1 = ?, IsCotisationCarte2 = ?,IsCotisationCarte3 = ?,"
                + "IsCotisationCarte4 = ?,IsCotisationCarte5 = ?,IsCotisationCarte6 = ?,"
                + "IsChaussettesPayeesEnOrdre = ?,IsCotisationEnOrdre = ?,IsLocationMaterielEnOrdre = ?,"
                + "IsFicheSignaletiqueEnOrdre = ?,IsTeeShirtsPayeesEnOrdre = ?,PaiementsEffectues = ?,"
                + "SeancesGratuites = ?,IsMaterielLoue = ?,DateFinDEscrime = ?"
                + " where GuidTireur = ?";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {

                    cmd.Parameters.AddWithValue("?", tableListeTireursData.Prenom);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.Nom);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.Birthdate);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.EmailPropre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.EmailPere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.EmailMere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.NomPere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.NomMere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.TelephonePropre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.TelephoneMere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.TelephonePere);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.FicheSignaletiqueUrl);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationAnnuelle);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte1);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte2);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte3);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte4);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte5);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationCarte6);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsChaussettesPayeesEnOrdre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsCotisationEnOrdre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsLocationMaterielEnOrdre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsFicheSignaletiqueEnOrdre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsTeeShirtsPayeesEnOrdre);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.PaiementsEffectues);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.SeancesGratuites);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.IsMaterielLoue);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.DateFinDEscrime);
                    cmd.Parameters.AddWithValue("?", tableListeTireursData.GuidTireur);                    

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("ModifierLesDatasDUnTireur", "Poules") });        
        }

        [HttpPost]
        public ActionResult ModifierUnTireur(MyRequestToModifierUnTireur myRequestModifierUnTireur)
        {
            string period2026_2027 = "2026-2027";
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQuery = "UPDATE TableListeTireursData SET Birthdate = ?"
                + " where GuidTireur = ? and Periode = ?";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
 
                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerBirthDate);
                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerGuidTireur.ToUpper());
                    cmd.Parameters.AddWithValue("?", period2026_2027);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            string mySelectQuerySecond = "UPDATE TableJourDesPoules SET DayMercredi = ?, DayVendredi = ?, DayDimanche = ?"
               + " where GuidTireur = ?";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuerySecond, conn))
                {

                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerDayMercrediSelected);
                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerDayVendrediSelected);
                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerDayDimancheSelected);
                    cmd.Parameters.AddWithValue("?", myRequestModifierUnTireur.NewComerGuidTireur);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [HttpGet]
        public ActionResult InitSession()
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            poulesViewModel.InitSession();

            return RedirectToAction("AfficherLesPoules", "Poules");
        }

        [HttpPost]
        public ActionResult AddScoreEliminationDirecte(MyRequestEliminationDirecteToSaveInPoule myRequestEliminationDirecteToSaveInPoule)
        {
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQuery = "UPDATE TableRésultatsDesEliminationsDirectes SET VictoireOuDéfaiteDuTireur1 = ?,VictoireOuDéfaiteDuTireur2 = ?, ScoreDuTireur1 = ?, ScoreDuTireur2 = ?, ScoreDejaIntroduit = ? "
                + " where DateDeLaPoule = ? and Poule = ? and Tireur1Guid = ? and Tireur2Guid = ?";


            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.InputScoreTireur1Guid > myRequestEliminationDirecteToSaveInPoule.InputScoreTireur2Guid ? "1" : "0");
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.InputScoreTireur2Guid > myRequestEliminationDirecteToSaveInPoule.InputScoreTireur1Guid ? "1" : "0");
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.InputScoreTireur1Guid);
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.InputScoreTireur2Guid);
                    cmd.Parameters.AddWithValue("?", "1");
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.DateDuJourWithoutDay);
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.PouleSelected);
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.Tireur1Guid.ToString().TrimEnd());
                    cmd.Parameters.AddWithValue("?", myRequestEliminationDirecteToSaveInPoule.Tireur2Guid.ToString().TrimEnd());

                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            PoulesViewModel poulesViewModelTmp = new PoulesViewModel(Server);
            poulesViewModelTmp.InitSession();

            return Json(new { redirectUrl = Url.Action("ChangeRoundPourShowEliminationsDirectes", "Poules", new { roundSelected = myRequestEliminationDirecteToSaveInPoule.Round, PouleSelected = myRequestEliminationDirecteToSaveInPoule.PouleSelected }) });
        }

        [HttpPost]
        public ActionResult AddScoreToTireursSelected(MyRequestScoreToSaveInPoule myRequestScoreToSaveInPoule)
        {
            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            string mySelectQueryDelete1 = @" DELETE FROM TableRésultatsDesPoules WHERE RTRIM(Tireur1Guid) = @t1 AND RTRIM(Tireur2Guid) = @t2 AND Poule = @poule";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryDelete1, conn))
                {
                    cmd.Parameters.AddWithValue("@t1", myRequestScoreToSaveInPoule.Tireur1Guid.ToString().TrimEnd());
                    cmd.Parameters.AddWithValue("@t2", myRequestScoreToSaveInPoule.Tireur2Guid.ToString().TrimEnd());
                    cmd.Parameters.AddWithValue("@poule", myRequestScoreToSaveInPoule.PouleSelected);

                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            string mySelectQueryDelete2 = @" DELETE FROM TableRésultatsDesPoules WHERE RTRIM(Tireur2Guid) = @t1 AND RTRIM(Tireur1Guid) = @t2 AND Poule = @poule";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryDelete2, conn))
                {
                    cmd.Parameters.AddWithValue("@t1", myRequestScoreToSaveInPoule.Tireur1Guid.ToString().TrimEnd());
                    cmd.Parameters.AddWithValue("@t2", myRequestScoreToSaveInPoule.Tireur2Guid.ToString().TrimEnd());
                    cmd.Parameters.AddWithValue("@poule", myRequestScoreToSaveInPoule.PouleSelected);

                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }


            string mySelectQuery2 = "INSERT INTO TableRésultatsDesPoules (Poule, Tireur1Guid,Tireur2Guid,DateDeLaPoule ,VictoireOuDéfaiteDuTireur1,VictoireOuDéfaiteDuTireur2,ScoreDuTireur1,ScoreDuTireur2, QuestionMeneOuNon) " +
                "Values ('" + myRequestScoreToSaveInPoule.PouleSelected + "','"
                + myRequestScoreToSaveInPoule.Tireur1Guid.ToString().TrimEnd() + "','"
                + myRequestScoreToSaveInPoule.Tireur2Guid.ToString().TrimEnd() + "','"
                + poulesViewModel.DateDuJourWithoutDayLabel + "','"
                + (myRequestScoreToSaveInPoule.Vainqueur == 1 ? "1" : "0") + "','"
                + (myRequestScoreToSaveInPoule.Vainqueur == 2 ? "1" : "0") + "','"
                + myRequestScoreToSaveInPoule.ScoreTireur1 + "','"
                + myRequestScoreToSaveInPoule.ScoreTireur2 + "','"
                + myRequestScoreToSaveInPoule.QuestionMeneOuNon + "')";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery2, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [HttpPost]
        public ActionResult TraiterTableau(MyRequestResultatsPoule myRequestResultatsPoule, string pouleSelected)
        {
            myRequestResultatsPoule.ClassResultatsList.RemoveAll(x => x.NombreDeVictoiresParMatchs == null);

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            List<ClassPoulesDuJour> poules = poulesViewModel.PoulesDuJourList.Where(x => x.Poule == pouleSelected).ToList();

            int index = 0;

            foreach (ClassResultats classResultats in myRequestResultatsPoule.ClassResultatsList)
            {
                classResultats.TireurGuid = poules[index].TireurGuid;
                classResultats.Tireur = poules[index].Tireur;
                index++;
            }

            List<ClassResultats> classResultatsList = myRequestResultatsPoule.ClassResultatsList.OrderByDescending(x => x.NombreDeVictoiresParMatchs).ThenByDescending(x => int.Parse(x.TDMoinsTR)).ThenByDescending(x => int.Parse(x.TD)).ThenBy(x => x.Tireur).ToList();

            int nombreRoundMax = GetTableau(index);
            int nombreDePlaces = CalculerNombreDePlaces(myRequestResultatsPoule.ClassResultatsList.Count);
            int nombreDeMatchs = nombreDePlaces / 2;
            List<ClassRound> roundsList = new List<ClassRound>() { };

            for (int loop = 1; loop <= nombreDeMatchs; loop++)
            {
                int indexAdversaire = nombreDePlaces + 1 - loop;

                roundsList.Add(new ClassRound()
                {
                    Tireur1Guid = classResultatsList[loop - 1].TireurGuid,
                    Tireur1Name = classResultatsList[loop - 1].Tireur,
                    Tireur2Guid = indexAdversaire <= classResultatsList.Count ? classResultatsList[indexAdversaire - 1].TireurGuid : new Guid(),
                    Tireur2Name = indexAdversaire <= classResultatsList.Count ? classResultatsList[indexAdversaire - 1].Tireur : "",
                    DateDuJourWithoutDay = poulesViewModel.DateDuJourWithoutDayLabel,
                    PouleSelected = pouleSelected,
                    Round = nombreRoundMax == 2 ? "Finale" : "1/" + (nombreRoundMax / 2).ToString(),
                    IndexTireur1 = loop,
                    IndexTireur2 = indexAdversaire
                });
            }

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";

            OleDbConnection myConnection = new OleDbConnection(ConnectionString);

            foreach (var round in roundsList)
            {
                var victoireOuDéfaiteDuTireur1 = (round.Tireur2Guid.ToString().TrimEnd() == Guid.Empty.ToString()) ? "1" : null;
                var victoireOuDéfaiteDuTireur2 = (round.Tireur2Guid.ToString().TrimEnd() == Guid.Empty.ToString()) ? "0" : null;

                var scoreDejaIntroduit = (round.Tireur2Guid.ToString().TrimEnd() == Guid.Empty.ToString()) ? "1" : "0";

                var scoreDuTireur1 = (round.Tireur2Guid.ToString().TrimEnd() == Guid.Empty.ToString()) ? "15" : "0";
                var scoreDuTireur2 = (round.Tireur2Guid.ToString().TrimEnd() == Guid.Empty.ToString()) ? "0" : "0";

                if (victoireOuDéfaiteDuTireur1 == null)
                {
                    string mySelectQuery2 = "INSERT INTO TableRésultatsDesEliminationsDirectes " +
                        "(Poule, Tireur1Guid,Tireur2Guid,DateDeLaPoule," +
                        "ScoreDuTireur1,ScoreDuTireur2, Round, IndexTireur1, IndexTireur2, tireur1Name,tireur2Name,ScoreDejaIntroduit) " +
                        "Values (@param1, @param2,@param3,@param4,@param7,@param8,@param9,@param10,@param11,@param12,@param13,@param14)";


                    using (var conn = new OleDbConnection(ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new OleDbCommand(mySelectQuery2, conn))
                        {
                            cmd.Parameters.AddWithValue("@param1", round.PouleSelected);
                            cmd.Parameters.AddWithValue("@param2", round.Tireur1Guid.ToString().TrimEnd());
                            cmd.Parameters.AddWithValue("@param3", round.Tireur2Guid.ToString().TrimEnd());
                            cmd.Parameters.AddWithValue("@param4", round.DateDuJourWithoutDay);
                            cmd.Parameters.AddWithValue("@param7", scoreDuTireur1);
                            cmd.Parameters.AddWithValue("@param8", scoreDuTireur2);
                            cmd.Parameters.AddWithValue("@param9", round.Round);
                            cmd.Parameters.AddWithValue("@param10", round.IndexTireur1);
                            cmd.Parameters.AddWithValue("@param11", round.IndexTireur2);
                            cmd.Parameters.AddWithValue("@param12", round.Tireur1Name);
                            cmd.Parameters.AddWithValue("@param13", round.Tireur2Name);
                            cmd.Parameters.AddWithValue("@param14", scoreDejaIntroduit);

                            using (var reader = cmd.ExecuteReader())
                            {

                            }
                        }
                    }
                }
                else
                {
                    string mySelectQuery2 = "INSERT INTO TableRésultatsDesEliminationsDirectes " +
                        "(Poule, Tireur1Guid,Tireur2Guid,DateDeLaPoule ,VictoireOuDéfaiteDuTireur1,VictoireOuDéfaiteDuTireur2," +
                        "ScoreDuTireur1,ScoreDuTireur2, Round, IndexTireur1, IndexTireur2, Tireur1Name,Tireur2Name,ScoreDejaIntroduit) " +
                        "Values (@param1, @param2,@param3,@param4,@param5,@param6,@param7,@param8,@param9,@param10,@param11 ,@param12 ,@param13,@param14 ) ";

                    using (var conn = new OleDbConnection(ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new OleDbCommand(mySelectQuery2, conn))
                        {
                            cmd.Parameters.AddWithValue("@param1", round.PouleSelected);
                            cmd.Parameters.AddWithValue("@param2", round.Tireur1Guid.ToString().TrimEnd());
                            cmd.Parameters.AddWithValue("@param3", round.Tireur2Guid.ToString().TrimEnd());
                            cmd.Parameters.AddWithValue("@param4", round.DateDuJourWithoutDay);
                            cmd.Parameters.AddWithValue("@param5", victoireOuDéfaiteDuTireur1);
                            cmd.Parameters.AddWithValue("@param6", victoireOuDéfaiteDuTireur2);
                            cmd.Parameters.AddWithValue("@param7", scoreDuTireur1);
                            cmd.Parameters.AddWithValue("@param8", scoreDuTireur2);
                            cmd.Parameters.AddWithValue("@param9", round.Round);
                            cmd.Parameters.AddWithValue("@param10", round.IndexTireur1);
                            cmd.Parameters.AddWithValue("@param11", round.IndexTireur2);
                            cmd.Parameters.AddWithValue("@param12", round.Tireur1Name);
                            cmd.Parameters.AddWithValue("@param13", round.Tireur2Name);
                            cmd.Parameters.AddWithValue("@param14", scoreDejaIntroduit);

                            using (var reader = cmd.ExecuteReader())
                            {

                            }
                        }
                    }
                }
            }

            poulesViewModel.InitSession();

            return Json(new { redirectUrl = Url.Action("AfficherLesPoules", "Poules") });
        }

        [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
        public ActionResult Statistiques(string tireurSelected, string adversaireSelected, string armeSelected)
        {
            StatistiquesViewModel statistiquesViewModel = new StatistiquesViewModel(Server);
            statistiquesViewModel.TireurSelected = tireurSelected;
            statistiquesViewModel.AdversaireSelected = adversaireSelected;
            statistiquesViewModel.ArmeSelected = armeSelected;
            return View(statistiquesViewModel);
        }

        [HttpGet]
        public JsonResult GetProgressionData(string userNameIndex, string adversaire)
        {
            string nameSelected = GetNameSelected(userNameIndex);

            List<ClassStatistiqueTireur> jours = GetJours(nameSelected);

            foreach (var jour in jours)
            {
                GetMatchs(jour);

                foreach (var match in jour.Matchs)
                {
                    match.TireurAdversaire = GetAdversaireName(match.Tireur2Guid);
                    if (nameSelected == match.TireurAdversaire)
                        match.TireurAdversaire = GetAdversaireName(match.Tireur1Guid);
                }
            }

            var dates = jours.Select(j => j.DateDeLaPoule).Distinct().OrderBy(d => d).ToList();

            var data = new List<int?>();

            foreach (var date in dates)
            {
                var match = jours
                    .Where(j => j.DateDeLaPoule == date)
                    .SelectMany(j => j.Matchs)
                    .FirstOrDefault(m => m.TireurAdversaire == adversaire);

                int? score = null;

                if (match != null)
                {
                    score = (match.Tireur1Guid == jours[0].TireurGuid)
                        ? match.ScoreDuTireur1
                        : match.ScoreDuTireur2;
                }

                data.Add(score);
            }

            return Json(new
            {
                labels = dates,
                datasets = new[]
                {
            new {
                label = adversaire,
                data = data,
                borderColor = "rgb(75, 192, 192)",
                backgroundColor = "rgb(75, 192, 192)",
                fill = false,
                tension = 0.2
            }
        }
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SavePresences(List<string> tireurs, string dateDuJour)
        {
            DateTime d = DateTime.ParseExact(dateDuJour, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string dateDuJourFormatted = d.ToString("dd/MM/yyyy");

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);

            SavePresencesInDB(poulesViewModel, dateDuJourFormatted, tireurs, dateDuJour);

            PreparePoules(poulesViewModel, tireurs, dateDuJour);

            return Json(new { Success = true });
        }

        [HttpGet]
        public ActionResult SearchDatesPresenceTireur(Guid guidTireurSelected)
        {
            List<string> TireurPresenceDates = new List<string>() { };

            PoulesViewModel poulesViewModel = new PoulesViewModel(Server);
            string nomTireurSelectionne = poulesViewModel.ListTireurs.FirstOrDefault(x => x.Key == guidTireurSelected).Value;
            
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQuery = " SELECT DateDeLaPoule FROM TableDesTireursPourUnePouleDuJour Where Tireur = ? GROUP BY DateDeLaPoule";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("?", nomTireurSelectionne);

                    using (var myReader = cmd.ExecuteReader())
                    {
                        while (myReader.Read())
                        {
                            string dateDeLaPoule = (string)myReader["DateDeLaPoule"];
                            TireurPresenceDates.Add(dateDeLaPoule);
                        }
                    }
                }
            }

            TireurPresenceDates = TireurPresenceDates.OrderByDescending(d => DateTime.ParseExact(d,"dd/MM/yyyy",CultureInfo.InvariantCulture)).ToList();

            return PartialView("PartialViewDatePresenceList", TireurPresenceDates);

        }

        #region  All Methods Private
        private void PreparePoules(PoulesViewModel poulesViewModel, List<string> tireurs, string dateDuJour)
        {
            string period2026_2027 = "2026-2027";




            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(Server, period2026_2027,true);
            List<TableListeTireursData> tableTireursFiltered = tableTireurs.Where(x => tireurs.Contains(x.GuidTireur)).ToList();

            List<TableListeTireursData> tableTireursFilteredWithCategorieU11 = new List<TableListeTireursData>() { };
            List<TableListeTireursData> tableTireursFilteredWithCategorieU13 = new List<TableListeTireursData>() { };
            List<TableListeTireursData> tableTireursFilteredWithCategorieU15 = new List<TableListeTireursData>() { };
            List<TableListeTireursData> tableTireursFilteredWithCategorieSenior = new List<TableListeTireursData>() { };

            switch (poulesViewModel.DateDuJourOnlyDayLabel.ToLower())
            {
                case "mercredi":
                    tableTireursFilteredWithCategorieU11 = tableTireursFiltered.Where(x => x.DayMercredi == "Poule U11").ToList();
                    tableTireursFilteredWithCategorieU13 = tableTireursFiltered.Where(x => x.DayMercredi == "Poule U13").ToList();
                    tableTireursFilteredWithCategorieU15 = tableTireursFiltered.Where(x => x.DayMercredi == "Poule U15").ToList();
                    tableTireursFilteredWithCategorieSenior = tableTireursFiltered.Where(x => x.DayMercredi == "Poule Senior").ToList();
                    break;
                case "vendredi":
                    tableTireursFilteredWithCategorieU11 = tableTireursFiltered.Where(x => x.DayVendredi == "Poule U11").ToList();
                    tableTireursFilteredWithCategorieU13 = tableTireursFiltered.Where(x => x.DayVendredi == "Poule U13").ToList();
                    tableTireursFilteredWithCategorieU15 = tableTireursFiltered.Where(x => x.DayVendredi == "Poule U15").ToList();
                    tableTireursFilteredWithCategorieSenior = tableTireursFiltered.Where(x => x.DayVendredi == "Poule Senior").ToList();
                    break;
                case "dimanche":
                    tableTireursFilteredWithCategorieU11 = tableTireursFiltered.Where(x => x.DayDimanche == "Poule U11").ToList();
                    tableTireursFilteredWithCategorieU13 = tableTireursFiltered.Where(x => x.DayDimanche == "Poule U13").ToList();
                    tableTireursFilteredWithCategorieU15 = tableTireursFiltered.Where(x => x.DayDimanche == "Poule U15").ToList();
                    tableTireursFilteredWithCategorieSenior = tableTireursFiltered.Where(x => x.DayDimanche == "Poule Senior").ToList();
                    break;
            }

            if (tableTireursFilteredWithCategorieU11.Count < 3)
            {
                tableTireursFilteredWithCategorieU13.AddRange(tableTireursFilteredWithCategorieU11);
            }

            if (tableTireursFilteredWithCategorieU13.Count < 3)
            {
                tableTireursFilteredWithCategorieU15.AddRange(tableTireursFilteredWithCategorieU13);
            }

            if (tableTireursFilteredWithCategorieU15.Count < 3)
            {
                tableTireursFilteredWithCategorieSenior.AddRange(tableTireursFilteredWithCategorieU15);
            }

            AjoutTireursAUnePoule(poulesViewModel.DateDuJourWithoutDayLabel, tableTireursFilteredWithCategorieU11, "Poule U11");
            AjoutTireursAUnePoule(poulesViewModel.DateDuJourWithoutDayLabel, tableTireursFilteredWithCategorieU13, "Poule U13");
            AjoutTireursAUnePoule(poulesViewModel.DateDuJourWithoutDayLabel, tableTireursFilteredWithCategorieU15, "Poule U15");
            AjoutTireursAUnePoule(poulesViewModel.DateDuJourWithoutDayLabel, tableTireursFilteredWithCategorieSenior, "Poule Senior");

            poulesViewModel.InitSession();
        }

        private void AjoutTireursAUnePoule(string dateDuJourWithoutDayLabel, List<TableListeTireursData> tableTireursFilteredWithCategorieU11, string pouleSelected)
        {
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";


            string mySelectQueryDelete2 = @" DELETE FROM TableDesTireursPourUnePouleDuJour WHERE DateDeLaPoule = @t1 and Poule = @t2";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryDelete2, conn))
                {
                    cmd.Parameters.AddWithValue("@t1", dateDuJourWithoutDayLabel);
                    cmd.Parameters.AddWithValue("@t2", pouleSelected);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            foreach (var tireur in tableTireursFilteredWithCategorieU11)
            {
                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();

                    string mySelectQuery = "INSERT INTO TableDesTireursPourUnePouleDuJour (DateDeLaPoule, Poule, Tireur) Values ('"
                        + dateDuJourWithoutDayLabel + "','" + pouleSelected + "','" + tireur.Prenom + " " + tireur.Nom + "')";

                    using (var cmd = new OleDbCommand(mySelectQuery, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {

                        }
                    }
                }
            }
        }


        private void SavePresencesInDB(PoulesViewModel poulesViewModel, string dateDuJourFormatted, List<string> tireurs, string dateDuJour)
        {
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Persist Security Info=True";
            string mySelectQueryDelete2 = @" DELETE FROM TableDesPresences WHERE DateDuJour = @t1";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryDelete2, conn))
                {
                    cmd.Parameters.AddWithValue("@t1", dateDuJourFormatted);

                    using (var reader = cmd.ExecuteReader())
                    {
                    }
                }
            }

            foreach (string tireurGuid in tireurs)
            {
                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();

                    string mySelectQuery2 = "INSERT INTO TableDesPresences (DateDuJour, GuidTireur, Nom, Prenom ) Values (@param1, @param2, @param3, @param4)";


                    using (var cmd = new OleDbCommand(mySelectQuery2, conn))
                    {
                        cmd.Parameters.AddWithValue("@param1", dateDuJourFormatted);
                        cmd.Parameters.AddWithValue("@param2", tireurGuid);
                        cmd.Parameters.AddWithValue("@param3", poulesViewModel.ListTireursPourLesPresences.FirstOrDefault(x => x.Value.GuidTireur == tireurGuid).Value.Nom);
                        cmd.Parameters.AddWithValue("@param4", poulesViewModel.ListTireursPourLesPresences.FirstOrDefault(x => x.Value.GuidTireur == tireurGuid).Value.Prenom);

                        using (var reader = cmd.ExecuteReader())
                        {
                        }
                    }
                }
            }
        }
        private string GetArmePratiquee(string dateDeLaPoule)
        {
            string arme = string.Empty;

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQueryRechercheArme = " SELECT * FROM TableDateAvecArmePratiquee Where DateDeLaPoule = '" + dateDeLaPoule + "'";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQueryRechercheArme, conn))
                {
                    using (var myReaderRechercheArme = cmd.ExecuteReader())
                    {
                        while (myReaderRechercheArme.Read())
                        {
                            arme = (string)myReaderRechercheArme["Arme"];
                        }
                    }
                }
            }
            return arme;
        }

        private string GetAdversaireName(Guid tireur2Guid)
        {
            string tireur = string.Empty;
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQuery = "SELECT * FROM TableDesTireursPourUnePouleDuJour WHERE TireurGuid = '" + tireur2Guid + "'";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var myReader = cmd.ExecuteReader())
                    {
                        while (myReader.Read())
                        {
                            tireur = (string)myReader["Tireur"];

                        }
                    }
                }
            }
            return tireur;
        }

        private void GetMatchs(ClassStatistiqueTireur tireur)
        {
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQuery = "SELECT * FROM TableRésultatsDesPoules WHERE Tireur1Guid = '" + tireur.TireurGuid + "' or Tireur2Guid = '" + tireur.TireurGuid + "'";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var myReader = cmd.ExecuteReader())
                    {
                        while (myReader.Read())
                        {
                            string poule = (string)myReader["Poule"];
                            int scoreDuTireur1 = (int)myReader["ScoreDuTireur1"];
                            int scoreDuTireur2 = (int)myReader["ScoreDuTireur2"];
                            bool victoireOuDéfaiteDuTireur1 = (bool)myReader["VictoireOuDéfaiteDuTireur1"];
                            bool victoireOuDéfaiteDuTireur2 = (bool)myReader["VictoireOuDéfaiteDuTireur2"];

                            string guidStr1 = myReader["Tireur1Guid"].ToString().Trim();
                            Guid tireur1Guid = Guid.Parse(guidStr1);

                            string guidStr2 = myReader["Tireur2Guid"].ToString().Trim();
                            Guid tireur2Guid = Guid.Parse(guidStr2);

                            tireur.Matchs.Add(new StatistiqueMatch()
                            {
                                Poule = poule,
                                Tireur1Guid = tireur1Guid,
                                Tireur2Guid = tireur2Guid,
                                ScoreDuTireur1 = scoreDuTireur1,
                                ScoreDuTireur2 = scoreDuTireur2,
                                VictoireOuDéfaiteDuTireur1 = victoireOuDéfaiteDuTireur1,
                                VictoireOuDéfaiteDuTireur2 = victoireOuDéfaiteDuTireur2
                            });
                        }
                    }
                }
            }
        }

        private List<ClassStatistiqueTireur> GetJours(string nameSelected)
        {
            List<ClassStatistiqueTireur> matchsList = new List<ClassStatistiqueTireur>() { };

            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQuery = "SELECT * FROM TableDesTireursPourUnePouleDuJour WHERE Tireur = '" + nameSelected + "'";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var myReader = cmd.ExecuteReader())
                    {
                        while (myReader.Read())
                        {
                            Guid tireurGuid = (Guid)myReader["TireurGuid"];
                            string tireur = (string)myReader["Tireur"];
                            string dateDeLaPoule = (string)myReader["DateDeLaPoule"];
                            matchsList.Add(new ClassStatistiqueTireur()
                            {
                                TireurGuid = tireurGuid,
                                Tireur = tireur,
                                DateDeLaPoule = dateDeLaPoule
                            });
                        }
                    }
                }
            }

            return matchsList;
        }

        private string GetNameSelected(string userNameIndex)
        {
            var index = (TireurIndex)Enum.Parse(typeof(TireurIndex), userNameIndex);
            switch (index)
            {
                case TireurIndex.RémiSoyez:
                    return "Rémi";
                case TireurIndex.FélixTrannoy:
                    return "Félix";
                case TireurIndex.OscarDeblocq:
                    return "Oscar Deblocq";
                case TireurIndex.FabriceRazanajao:
                    return "Fabrice";
                case TireurIndex.AbelMotte:
                    return "Abel";
                case TireurIndex.RomainBracquart:
                    return "Romain";
                case TireurIndex.BenedictCosentini:
                    return "Benedict";
                case TireurIndex.ThéoCuchevalRasson:
                    return "Théo";
                case TireurIndex.GwendalLecomte:
                    return "Gwendal";
                case TireurIndex.SolalSchrouf:
                    return "Solal";
                case TireurIndex.LucasVerheye:
                    return "Lucas";
                case TireurIndex.SiméonTrovato:
                    return "Siméon";
                case TireurIndex.GabrielSegard:
                    return "Gabriel";
                case TireurIndex.EstebanDuthye:
                    return "Esteban";
                case TireurIndex.JeanMarcCucheval:
                    return "Jean-Marc";
                case TireurIndex.MatthieuTanis:
                    return "Matthieu";
                case TireurIndex.FlorianBauffe:
                    return "Florian";
                case TireurIndex.EleonoraColpaert:
                    return "Eleonora";
                case TireurIndex.OscarDucrot:
                    return "Oscar Ducrot";
                case TireurIndex.AmelLawrizy:
                    return "Amel";
                case TireurIndex.MaeVantroyen:
                    return "Maé";
                case TireurIndex.AmadoSimon:
                    return "Amado";
                case TireurIndex.RebeccaVandy:
                    return "Rebecca";
                case TireurIndex.EliotPunchoo:
                    return "Eliot";
                case TireurIndex.NoelMarieDransart:
                    return "Noël-Marie";
                case TireurIndex.JordanMestdagh:
                    return "Jordan";
                case TireurIndex.MartinSiu:
                    return "Martin";
                case TireurIndex.RaedwaldVercouter:
                    return "Raedwald";
                case TireurIndex.AnaelleIvanov:
                    return "Anaëlle";
                case TireurIndex.LiliMestdag:
                    return "Lili";
                case TireurIndex.BaptisteMotte:
                    return "Baptiste";
                case TireurIndex.ElodieMass:
                    return "ElodieMass";
                case TireurIndex.AuroreCarlier:
                    return "Aurore";
                default:
                    return "";
            }
        }

        private int GetTableau(int nbTireurs)
        {
            if (nbTireurs < 2)
                return 0;

            // Trouver la plus petite puissance de 2 >= nbTireurs
            int tableau = 1;
            while (tableau < nbTireurs)
                tableau *= 2;

            return tableau;
        }
        private int CalculerNombreDePlaces(int nbTireurs)
        {
            int roundMax = (int)Math.Ceiling(Math.Log(nbTireurs, 2)); return (int)Math.Pow(2, roundMax);
        }

        private bool ExistsRecord(string dateDuJourWithoutDay, string pouleSelected, string tireur)
        {
            bool existsRecord = false;
            var path = Server.MapPath("/App_Data/Poules.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
            string mySelectQuery = "SELECT * FROM TableDesTireursPourUnePouleDuJour WHERE DateDeLaPoule = '" + dateDuJourWithoutDay + "' AND Poule = '" + pouleSelected + "' AND Tireur = '" + tireur + "'";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            existsRecord = true;
                            break;
                        }
                    }
                }
            }

            return existsRecord;
        }
        #endregion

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
}