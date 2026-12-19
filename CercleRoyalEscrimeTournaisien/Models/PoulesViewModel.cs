using CercleRoyalEscrimeTournaisien.Mappers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;

namespace CercleRoyalEscrimeTournaisien.Models
{
    [Serializable]
    public class PoulesViewModel
    {

        private string period2026_2027 = "2026-2027";
        public PoulesViewModel(HttpServerUtilityBase serverTmp)
        {
            this.ServerTmp = serverTmp;

            ChargerListeDesPoulesPotentielles();
            ChargerPoulesDuJour();
            ChargerRésultatsDesPoulesDuJour();
            ChargerRésultatsDesElimintationsDirectesDuJour();
            ChargerDatesPourToutesLesPoules();
            CalculerAgeDeChaqueTireur();
        }
        public string NewGuidCreated
        { 
            get
            {
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, false);
                IDictionary<Guid, string>  ListTireursTmp = tableTireurs.ToDictionary(g => new Guid(g.GuidTireur), g => g.Prenom + " " + g.Nom);


                string guid = ListTireursTmp.Max(x => x.Key.ToString());
                string hex = guid.Replace("-", "");

                // convertir en entier 128 bits
                System.Numerics.BigInteger value = System.Numerics.BigInteger.Parse("0" + hex, System.Globalization.NumberStyles.HexNumber);

                value += 1;
                string newHex = value.ToString("x").PadLeft(32, '0');

                string newGuidGenerated =
                    newHex.Substring(0, 8) + "-" +
                    newHex.Substring(8, 4) + "-" +
                    newHex.Substring(12, 4) + "-" +
                    newHex.Substring(16, 4) + "-" +
                    newHex.Substring(20);                

                return newGuidGenerated;
            } 
        }
        public string NewComerPrenom { get; set; }
        public string NewComerNom { get; set; }
        public string NewComerBirthDate { get; set; }
        public string NewComerDayMercrediSelected { get; set; }
        public string NewComerDayVendrediSelected { get; set; }
        public string NewComerDayDimancheSelected { get; set; }

        public IDictionary<string, string> NewComerDayList
        {
            get
            {
                return PoulesList.ToDictionary(g => g.Poule, g => g.DescriptionDeLaPoule);                
            }
        }
        public HttpServerUtilityBase ServerTmp { get; set; }
        public List<ClassPoule> PoulesList { get; set; }
        public List<ClassAge> AgesList { get; set; }
        public List<ClassScore> ScoresList { get; set; }
        public List<ClassScoreEliminationsDirectes> ScoresEliminitationsDirectesList { get; set; }        
        public List<ClassScoreEliminationsDirectes> GetOrdreDesMatchs(List<ClassScoreEliminationsDirectes> scores)
        {
            List<ClassScoreEliminationsDirectes> scoresResult = new List<ClassScoreEliminationsDirectes>() { };

            if (!scores.Any()) { return scores; }

            List<int> ordreDesMatchsList = GenerateFirstRound(scores.Count * 2);

            for (int i = 0; i < ordreDesMatchsList.Count; i += 2)
            {
                ClassScoreEliminationsDirectes score = scores.Where(x => x.IndexTireur1 == ordreDesMatchsList[i].ToString() || x.IndexTireur2 == ordreDesMatchsList[i].ToString()).First();
                scoresResult.Add(score);
            }

            return scoresResult;
        }
        public int GetPositionMatch(
            int nbMatchPremierTour,
            int nbMatchRound,
            int indexMatch)
        {
            int hauteurMatch = 100;
            int facteur ;
            if (nbMatchRound == 0) 
            {
                facteur = nbMatchPremierTour/2;    
            }
            else
            {
                facteur = nbMatchPremierTour / nbMatchRound;
            }


            int hauteurDeLaPremiereLigne = 40;

            return hauteurDeLaPremiereLigne + ((facteur - 1) * hauteurMatch / 2)
                   + (indexMatch * facteur * hauteurMatch);
        }
     
        public int GetRoundMaximum(string round)
        {
            if (string.IsNullOrWhiteSpace(round))
                throw new ArgumentException(nameof(round));

            var parts = round.Split('/');

            if (parts.Length == 2 && int.TryParse(parts[1], out int value))
            {
                return value * 2;
            }   

            return 0;
        }
        private List<int> GenerateFirstRound(int fencers)
        {
            switch (fencers)
            {
                case 2:
                    return new List<int> { 1, 2 };
                case 4:
                    return new List<int> { 1, 4, 3, 2 };
                case 8:
                    return new List<int> { 1, 8, 5, 4, 3, 6, 7, 2 };
                case 16:
                    return new List<int> { 1, 16, 9, 8, 5, 12, 13, 4, 3, 14, 11, 6, 7, 10, 15, 2 };
                case 32:
                    return new List<int> { 1, 32, 16, 17, 9, 24, 8, 25, 5, 28, 12, 21, 13, 20, 4, 29, 3, 30, 14, 19, 11, 22, 6, 27, 7, 26, 10, 23, 15, 18, 2, 31 };
                default:
                    return new List<int> { 1 };
            }
        }
        public string DateDuJourForPresence { get; set; }
        public List<ClassPoulesDuJour> PoulesDuJourList { get; set; }
        public List<ClassDatesPourToutesLesPoules> DatesPourToutesLesPoulesList { get; set; }
       
        public IDictionary<Guid, string> ListTireursToAddScore
        {
            get
            {
                if (string.IsNullOrEmpty(PouleSelected))
                {
                    return new Dictionary<Guid, string>() { };
                }

                return PoulesDuJourList.Where(x => x.Poule == PouleSelected).GroupBy(x => x.TireurGuid).ToDictionary(g => g.Key, g => g.First().Tireur);
            }
        }
        public IDictionary<Guid, string> ListTireurs
        {
            get
            {
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, true);
                return tableTireurs.ToDictionary(g => new Guid(g.GuidTireur), g => g.Prenom + " " + g.Nom);
            }
        }
        public IDictionary<string, string> ListArmes
        {
            get
            {
                return new Dictionary<string, string>()
                {
                    { "","" },
                    { "Fleuret","Fleuret" },
                    { "Epée","Epée" },
                    { "Sabre","Sabre" }
                };
            }
        }

        public string ArmeSelected { get; set; }
        public IDictionary<string, ClassPresence> ListTireursPourLesPresences
        {
            get
            {
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, true);
               return tableTireurs.Where(x=>x.GuidTireur != "239ED9DA-CB35-4E54-9610-CC872D07F90E").OrderBy(x=>x.Prenom).ToDictionary(
                        x => x.GuidTireur,
                        x => new ClassPresence
                        {
                            Nom = x.Nom,
                            Prenom = x.Prenom,
                            GuidTireur = x.GuidTireur
                        });
            }
        }
        public List<TableDesLecons> ListDesLecons
        {
            get
            {
                if (string.IsNullOrEmpty(ArmeSelected))
                {
                    return new List<TableDesLecons>() { };
                }

                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, true);

                List<TableDesLecons> tableDesLecons = baseDeDonnéesMapper.GetTableDesLecons(ArmeSelected, ServerTmp, period2026_2027);

                List<string> guidsToRemove = new List<string>
                {
                    "239ED9DA-CB35-4E54-9610-CC872D07F90C",
                    "239ED9DA-CB35-4E54-9610-CC872D07F90E",
                    "239ED9DA-CB35-4E54-9610-CC872D07F90D",
                    "239ED9DA-CB35-4E54-9610-CC872D07F8FE",
                    "239ED9DA-CB35-4E54-9610-CC872D07F923",
                    "239ED9DA-CB35-4E54-9610-CC872D07F8F1"
                };

                tableDesLecons.RemoveAll(x => guidsToRemove.Contains(x.GuidTireur));

                var validGuids = tableTireurs.Select(t => t.GuidTireur).ToHashSet();

                tableDesLecons.RemoveAll(x => !validGuids.Contains(x.GuidTireur));

                foreach (TableDesLecons lecon in tableDesLecons)
                {
                        lecon.Nom = tableTireurs.FirstOrDefault(x => x.GuidTireur == lecon.GuidTireur).Nom;
                        lecon.Prénom  = tableTireurs.FirstOrDefault(x => x.GuidTireur == lecon.GuidTireur).Prenom;
                        lecon.Birthdate = tableTireurs.FirstOrDefault(x => x.GuidTireur == lecon.GuidTireur).Birthdate;
                        lecon.Age = GetAge(tableTireurs.FirstOrDefault(x => x.GuidTireur == lecon.GuidTireur).Prenom + " " + tableTireurs.FirstOrDefault(x => x.GuidTireur == lecon.GuidTireur).Nom);
                    
                }

                return tableDesLecons;
            }
        }
        public List<TableListeTireursData> TableTireursPourconstruireLesPoules 
        {
            get
            {
                BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
                return baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, true);
            } 
        }
        public string ScoreTireur1 { get; set; }
        public string ScoreTireur2 { get; set; }
        public string Tireur1Selected { get; set; }
        public string TireurSelected { get; set; }
        public string Tireur2Selected { get; set; }
        public ClassEnumScreen.EnumScreen ScreenIndex { get; set; }
        public string GuidTireurSelected { get; set; }
        public string PouleSelected { get; set; }
        public string GetScoreVictoireOuDéfaite(Guid tireur1, Guid tireur2)
        {
            ClassScore score;

            if (ScoresList.Any(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2);
                return score.VictoireOuDéfaiteDuTireur1 ? "V" : "D";
            }
            else if (ScoresList.Any(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1);
                return score.VictoireOuDéfaiteDuTireur2 ? "V" : "D";
            }
            else
            {
                return string.Empty;
            }    
        }
        public string GetScore(Guid tireur1, Guid tireur2)
        {
            ClassScore score;

            if (ScoresList.Any(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2);
                return score.ScoreDuTireur1.ToString();
            }
            else if (ScoresList.Any(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1);
                return score.ScoreDuTireur2.ToString();
            }
            else
            {
                return string.Empty;
            } 
        }
        public int GetQuestionMeneOuNon(Guid tireur1, Guid tireur2)
        {
            ClassScore score;

            if (ScoresList.Any(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur1 && x.Tireur2Guid == tireur2);
                return score.QuestionMeneOuNon;
            }
            else if (ScoresList.Any(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1))
            {
                score = ScoresList.First(x => x.Tireur1Guid == tireur2 && x.Tireur2Guid == tireur1);
                return score.QuestionMeneOuNon;
            }
            else
            {
                return 3;
            }
        }
        public int GetAge(string tireur)
        {
            if (!AgesList.Any(x => x.Tireur == tireur))
            {
                return 0;
            }

            return AgesList.Where(x => x.Tireur == tireur).First().Age;
        }
        public bool ExistEliminationsDirectes(string dateDuJourWithoutDay, string pouleSelected)
        {
            return ScoresEliminitationsDirectesList.Any(x=>x.DateDeLaPoule == dateDuJourWithoutDay && x.PouleSelected == pouleSelected);
        }
        public DateTime DateDAujourdhui 
        { 
            get
            {
                string isOtherDateThanDateDuJour = this.GetValueStartsWith<string>("IsOtherDateThanDateDuJour");
                string otherDate = this.GetValueStartsWith<string>("OtherDate");

                if (isOtherDateThanDateDuJour == "true" && !string.IsNullOrEmpty(otherDate))
                {
                    if (DateTime.TryParseExact(otherDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        return parsedDate;
                    }
                }

                return DateTime.Now.AddDays(0);
            }
        }
        public bool IsDateDAujourdhuiEqualsDateNow
        {
            get
            {
//#if DEBUG
//                return true;
//#endif
                return DateDAujourdhui.ToString("ddMMyyyy") == DateTime.Now.ToString("ddMMyyyy");
            }
        }
        public string RoundSelected { get; set; }
        public string Score { get; set; }
        public IDictionary<string, string> RoundsList
        {
            get
            {
                return ScoresEliminitationsDirectesList.Where(x => x.PouleSelected == PouleSelected).GroupBy(x => x.Round).ToDictionary(g => g.Key, g => g.Key);
            }
        }
        public List<string> GetListeDesMatchs(int nombreDeTireurs)
        {
            switch (nombreDeTireurs)
            {
                case 2:
                    return new List<string>() { "1-2" };
                case 3:
                    return new List<string>() { "1-2", "1-3", "2-3" };
                case 4:
                    return new List<string>() { "1-4", "2-3", "1-3", "2-4", "3-4", "1-2" };
                case 5:
                    return new List<string>() { "1-5","2-4","3-5","1-4","2-3","4-5","1-3", "2-5", "3-4", "1-2" };
                case 6:
                    return new List<string>() { "1-6", "2-5", "3-4", "4-6", "3-5", "1-2", "2-4", "1-3", "5-6", "2-3", "1-4", "3-6", "1-5", "2-6", "4-5" };
                case 7:
                    return new List<string>() { "1-7", "2-6", "3-5", "4-7", "5-6", "1-3", "2-4", "6-7", "3-4", "1-5", "2-7", "4-5", "1-2", "3-7", "5-7", "1-4", "2-3", "3-6", "1-6", "4-6", "2-5" };
                case 8:
                    return new List<string>() { "1-8", "2-7", "3-6", "4-5", "1-7", "2-6", "3-5", "4-8", "1-6", "2-5", "3-4", "7-8", "1-5", "2-4", "6-8", "3-7", "1-4", "5-8", "2-3", "6-7", "1-3", "4-6", "5-7", "2-8", "1-2", "3-8", "4-7", "5-6" };
                case 9:
                    return new List<string>() { "2-9", "3-8", "4-7", "5-6", "1-9", "2-7", "3-6", "4-5", "1-8", "7-9", "2-5", "3-4", "1-7", "6-8", "5-9", "2-3", "1-6", "5-7", "4-8", "3-9", "1-5", "4-6", "3-7", "2-8", "1-4", "3-5", "2-6", "8-9", "1-3", "2-4", "6-9", "7-8", "1-2", "4-9", "5-8", "6-7" };
                case 10:
                    return new List<string>() {
        "1-10","2-9","3-8","4-7","5-6",
        "1-9","2-8","3-7","4-6","5-10",
        "1-8","2-7","3-6","4-5","9-10",
        "1-7","2-6","3-5","8-10","4-9",
        "1-6","2-5","3-4","7-10","8-9",
        "1-5","2-4","6-10","3-9","7-8",
        "1-4","2-3","5-10","6-9","8-7",
        "1-3","4-10","2-5","6-8","7-9",
        "1-2","3-10","4-9","5-8","6-7" };
                case 11:
                    return new List<string>() {
        "1-11","2-10","3-9","4-8","5-7","6-11",
        "1-10","2-9","3-8","4-7","5-6","11-9",
        "1-9","2-8","3-7","4-6","5-11","10-8",
        "1-8","2-7","3-6","4-11","5-10","9-7",
        "1-7","2-6","3-11","4-10","5-9","8-6",
        "1-6","2-11","3-10","4-9","5-8","7-11",
        "1-11","2-10","3-9","4-8","5-7","6-10",
        "1-10","2-9","3-8","4-7","5-6","11-8",
        "1-9","2-8","3-7","4-6","5-11","10-7",
        "1-8","2-7","3-6","4-11","5-10","9-6",
        "1-7","2-6","3-11","4-10","5-9","8-11"
    };
                case 12:
                    return new List<string>() {
        "1-12","2-11","3-10","4-9","5-8","6-7",
        "1-11","2-10","3-9","4-8","5-7","6-12",
        "1-10","2-9","3-8","4-7","5-6","11-12",
        "1-9","2-8","3-7","4-6","5-12","10-11",
        "1-8","2-7","3-6","4-12","5-11","9-10",
        "1-7","2-6","3-12","4-11","5-10","8-9",
        "1-6","2-12","3-11","4-10","5-9","7-8",
        "1-12","2-11","3-10","4-9","5-8","6-7",
        "1-11","2-10","3-9","4-8","5-7","6-12",
        "1-10","2-9","3-8","4-7","5-6","11-12",
        "1-9","2-8","3-7","4-6","5-12","10-11"
    };

                default:
                    return new List<string>() { };
            }
        }
        public string DateDuJourWithDayLabel
        {
            get
            {
                DateTime dateNow = DateDAujourdhui;
                var culture = new CultureInfo("fr-FR");
                string dateFormatee = dateNow.ToString("dddd, dd MMMM yyyy", culture);
                return dateFormatee;
            }
        }
        public string DateDuJourOnlyDayLabel
        {
            get
            {
                DateTime dateNow = DateDAujourdhui;
                var culture = new CultureInfo("fr-FR");
                string dateFormatee = dateNow.ToString("dddd", culture);
                return dateFormatee;
            }
        }
        public bool IsDayEscrime
        {
            get
            {
//#if DEBUG
//                return true;
//#endif
                return DateDuJourOnlyDayLabel.ToLower() == "mercredi" || DateDuJourOnlyDayLabel.ToLower() == "vendredi" || DateDuJourOnlyDayLabel.ToLower() == "dimanche";
            }
        }
        public string DateDuJourWithoutDayLabel
        {
            get
            {
                DateTime dateNow = DateDAujourdhui;
                var culture = new CultureInfo("fr-FR");
                string dateFormatee = dateNow.ToString("dd/MM/yyyy", culture);
                return dateFormatee;
            }
        }
        public string Jour
        {
            get
            {
                DateTime dateNow = DateDAujourdhui;
                var culture = new CultureInfo("fr-FR");
                string dateFormatee = dateNow.ToString("dddd", culture);
                return char.ToUpper(dateFormatee[0]) + dateFormatee.Substring(1);
            }
        }
        public  string GetRoundSuivant(string roundSelected)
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

        public void InitSession()
        {
            System.Web.HttpContext.Current.Session.Remove("ChargerListeDesPoulesPotentiellesSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerRésultatsDesPoulesDuJourSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerRésultatsDesElimintationsDirectesDuJourSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerPoulesDuJourSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerDatesPourToutesLesPoulesSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerListeDesTireursSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerTableListeTireursDataSession");
            System.Web.HttpContext.Current.Session.Remove("ChargerTableDesLecons");
        }

        private void ChargerListeDesPoulesPotentielles()
        {
            List<ClassPoule> chargerListeDesPoulesPotentiellesSession = this.GetValueStartsWith<List<ClassPoule>>("ChargerListeDesPoulesPotentiellesSession");
            if (chargerListeDesPoulesPotentiellesSession != null)
            {
                PoulesList = chargerListeDesPoulesPotentiellesSession;
            }
            else
            {
                PoulesList = new List<ClassPoule>() { };

                int epoqueDUtilisationPoule = 2;
                if (DateDAujourdhui < new DateTime(2026, 9, 26))
                {
                    epoqueDUtilisationPoule = 1;
                }

                var path = ServerTmp.MapPath("/App_Data/Poules.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
                string mySelectQuery = " SELECT * FROM TableListeDesPoules where EpoqueDUtilisationPoule = " + epoqueDUtilisationPoule;

                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(mySelectQuery, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string poule = (string)reader["Poule"];
                                string descriptionDeLaPoule = (string)reader["DescriptionDeLaPoule"];
                                int nombreDeTouchesMax = (int)reader["NombreDeTouchesMax"];
                                PoulesList.Add(new ClassPoule()
                                {
                                    Poule = poule,
                                    DescriptionDeLaPoule = descriptionDeLaPoule,
                                    NombreDeTouchesMax = nombreDeTouchesMax
                                });
                            }
                        }
                    }
                }

                System.Web.HttpContext.Current.Session.Add("ChargerListeDesPoulesPotentiellesSession", PoulesList);
            }                         
        }
        private void ChargerRésultatsDesPoulesDuJour()
        {
            List<ClassScore> chargerRésultatsDesPoulesDuJourSession = this.GetValueStartsWith<List<ClassScore>>("ChargerRésultatsDesPoulesDuJourSession");
            if (chargerRésultatsDesPoulesDuJourSession != null)
            {
                ScoresList = chargerRésultatsDesPoulesDuJourSession;
            }
            else
            {
                ScoresList = new List<ClassScore>() { };

                var path = ServerTmp.MapPath("/App_Data/Poules.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
                string mySelectQuery = " SELECT * FROM TableRésultatsDesPoules where DateDeLaPoule = '" + DateDuJourWithoutDayLabel + "'";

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

                                string guidStr1 = myReader["Tireur1Guid"].ToString().Trim();
                                Guid tireur1Guid = Guid.Parse(guidStr1);

                                string guidStr2 = myReader["Tireur2Guid"].ToString().Trim();
                                Guid tireur2Guid = Guid.Parse(guidStr2);

                                bool victoireOuDéfaiteDuTireur1 = (bool)myReader["VictoireOuDéfaiteDuTireur1"];
                                bool victoireOuDéfaiteDuTireur2 = (bool)myReader["VictoireOuDéfaiteDuTireur2"];
                                int scoreDuTireur1 = (int)myReader["ScoreDuTireur1"];
                                int scoreDuTireur2 = (int)myReader["ScoreDuTireur2"];
                                int questionMeneOuNon = (int)myReader["QuestionMeneOuNon"];
                                ScoresList.Add(new ClassScore()
                                {
                                    Poule = poule,
                                    Tireur1Guid = tireur1Guid,
                                    Tireur2Guid = tireur2Guid,
                                    VictoireOuDéfaiteDuTireur1 = victoireOuDéfaiteDuTireur1,
                                    VictoireOuDéfaiteDuTireur2 = victoireOuDéfaiteDuTireur2,
                                    ScoreDuTireur1 = scoreDuTireur1,
                                    ScoreDuTireur2 = scoreDuTireur2,
                                    QuestionMeneOuNon = questionMeneOuNon
                                });
                            }
                        }
                    }
                }

                System.Web.HttpContext.Current.Session.Add("ChargerRésultatsDesPoulesDuJourSession", ScoresList);

            }      
        }
        private void ChargerRésultatsDesElimintationsDirectesDuJour()
        {
            List<ClassScoreEliminationsDirectes> chargerRésultatsDesElimintationsDirectesDuJourSession = this.GetValueStartsWith<List<ClassScoreEliminationsDirectes>>("ChargerRésultatsDesElimintationsDirectesDuJourSession");
            if (chargerRésultatsDesElimintationsDirectesDuJourSession != null)
            {
                ScoresEliminitationsDirectesList = chargerRésultatsDesElimintationsDirectesDuJourSession;
            }
            else
            {
                ScoresEliminitationsDirectesList = new List<ClassScoreEliminationsDirectes>() { };

                var path = ServerTmp.MapPath("/App_Data/Poules.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
                string mySelectQuery = " SELECT * FROM TableRésultatsDesEliminationsDirectes where DateDeLaPoule = '" + DateDuJourWithoutDayLabel + "'";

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
                                string dateDeLaPoule = (string)myReader["DateDeLaPoule"];
                                string round = (string)myReader["Round"];
                                string indexTireur1 = (string)myReader["IndexTireur1"];
                                string indexTireur2 = (string)myReader["IndexTireur2"];
                                string tireur1Name = (string)myReader["Tireur1Name"];
                                string tireur2Name = (string)myReader["Tireur2Name"];

                                string guidStr1 = myReader["Tireur1Guid"].ToString().Trim();
                                Guid tireur1Guid = Guid.Parse(guidStr1);

                                string guidStr2 = myReader["Tireur2Guid"].ToString().Trim();
                                Guid tireur2Guid = Guid.Parse(guidStr2);

                                bool victoireOuDéfaiteDuTireur1 = (bool)myReader["VictoireOuDéfaiteDuTireur1"];
                                bool victoireOuDéfaiteDuTireur2 = (bool)myReader["VictoireOuDéfaiteDuTireur2"];

                                bool scoreDejaIntroduit = (bool)myReader["ScoreDejaIntroduit"];

                                int scoreDuTireur1 = (int)myReader["ScoreDuTireur1"];
                                int scoreDuTireur2 = (int)myReader["ScoreDuTireur2"];
                                ScoresEliminitationsDirectesList.Add(new ClassScoreEliminationsDirectes()
                                {
                                    DateDeLaPoule = dateDeLaPoule,
                                    PouleSelected = poule,
                                    Tireur1Guid = tireur1Guid,
                                    Tireur2Guid = tireur2Guid,
                                    VictoireOuDéfaiteDuTireur1 = victoireOuDéfaiteDuTireur1,
                                    VictoireOuDéfaiteDuTireur2 = victoireOuDéfaiteDuTireur2,
                                    ScoreDuTireur1 = scoreDuTireur1,
                                    ScoreDuTireur2 = scoreDuTireur2,
                                    Round = round,
                                    IndexTireur1 = indexTireur1,
                                    IndexTireur2 = indexTireur2,
                                    Tireur1Name = tireur1Name,
                                    Tireur2Name = tireur2Name,
                                    ScoreDejaIntroduit = scoreDejaIntroduit
                                });
                            }
                        }
                    }
                }

                System.Web.HttpContext.Current.Session.Add("ChargerRésultatsDesElimintationsDirectesDuJourSession", ScoresEliminitationsDirectesList);
            }           
        }
        private void ChargerPoulesDuJour()
        {
            List<ClassPoulesDuJour> chargerPoulesDuJourSession = this.GetValueStartsWith<List<ClassPoulesDuJour>>("ChargerPoulesDuJourSession");
            if (chargerPoulesDuJourSession != null)
            {
                PoulesDuJourList = chargerPoulesDuJourSession;
            }
            else
            {
                PoulesDuJourList = new List<ClassPoulesDuJour>() { };

                var path = ServerTmp.MapPath("/App_Data/Poules.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
                string mySelectQuery = " SELECT * FROM TableDesTireursPourUnePouleDuJour where DateDeLaPoule = '" + DateDuJourWithoutDayLabel + "'";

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
                                string poule = (string)myReader["Poule"];
                                string tireur = (string)myReader["Tireur"];
                                PoulesDuJourList.Add(new ClassPoulesDuJour()
                                {
                                    TireurGuid = tireurGuid,
                                    Poule = poule,
                                    Tireur = tireur
                                });
                            }
                        }
                    }
                }

                System.Web.HttpContext.Current.Session.Add("ChargerPoulesDuJourSession", PoulesDuJourList);
            }                       
        }
        private void CalculerAgeDeChaqueTireur()
        {
            AgesList = new List<ClassAge>() { };

            BaseDeDonnéesMapper baseDeDonnéesMapper = new BaseDeDonnéesMapper();
            List<TableListeTireursData> tableTireurs = baseDeDonnéesMapper.GetTableListeTireursData(ServerTmp, period2026_2027, true);

            foreach (var tireur in tableTireurs)
            {
                AgesList.Add(new ClassAge()
                {
                    Tireur = tireur.Prenom + " " + tireur.Nom,
                    Age = GetAgeByDateDeNaissance(Convert.ToDateTime(tireur.Birthdate)) 
                });
            }
        }
        private int GetAgeByDateDeNaissance(DateTime dateNaissance)
        {
            if (dateNaissance.ToString("dd/MM/yyyy") == DateTime.MaxValue.ToString("dd/MM/yyyy"))
            {
                return 0;
            }

            var today = DateTime.Today;
            int age = today.Year - dateNaissance.Year;

            // Si l'anniversaire n'est pas encore passé cette année, on retire 1
            if (dateNaissance.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
        private void ChargerDatesPourToutesLesPoules()
        {
            List<ClassDatesPourToutesLesPoules> chargerDatesPourToutesLesPoulesSession = this.GetValueStartsWith<List<ClassDatesPourToutesLesPoules>>("ChargerDatesPourToutesLesPoulesSession");
            if (chargerDatesPourToutesLesPoulesSession != null)
            {
                DatesPourToutesLesPoulesList = chargerDatesPourToutesLesPoulesSession;
            }
            else
            {
                DatesPourToutesLesPoulesList = new List<ClassDatesPourToutesLesPoules>() { };

                var path = ServerTmp.MapPath("/App_Data/Poules.accdb");
                string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";
                string mySelectQuery = " SELECT DateDeLaPoule FROM TableDesTireursPourUnePouleDuJour GROUP BY DateDeLaPoule";

                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(mySelectQuery, conn))
                    {
                        using (var myReader = cmd.ExecuteReader())
                        {
                            while (myReader.Read())
                            {
                                string dateDeLaPoule = (string)myReader["DateDeLaPoule"];

                                DatesPourToutesLesPoulesList.Add(new ClassDatesPourToutesLesPoules()
                                {
                                    DateDeLaPoule = dateDeLaPoule,
                                });
                            }
                        }
                    }
                }

                var armesParDate = new Dictionary<string, string>();

                string sql = "SELECT DateDeLaPoule, Arme FROM TableDateAvecArmePratiquee";

                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string date = reader.GetString(reader.GetOrdinal("DateDeLaPoule"));
                            string arme = reader.GetString(reader.GetOrdinal("Arme"));

                            armesParDate[date] = arme;
                        }
                    }
                }

                foreach (var date in DatesPourToutesLesPoulesList)
                {
                    if (armesParDate.TryGetValue(date.DateDeLaPoule, out string arme))
                    {
                        date.Arme = arme;
                    }
                }                

                System.Web.HttpContext.Current.Session.Add("ChargerDatesPourToutesLesPoulesSession", DatesPourToutesLesPoulesList);
            }                
        }
        private T GetValueStartsWith<T>(string key)
        {
            var lastSessionKey = System.Web.HttpContext.Current.Session.Keys.Cast<string>()
                .LastOrDefault(x => x.StartsWith(key));

            if (string.IsNullOrEmpty(lastSessionKey))
                return default(T);

            return (T)Convert.ChangeType(HttpContext.Current.Session[lastSessionKey], typeof(T));
        }      
    }

    public class ClassPresence
    {
        public string GuidTireur { get; set; }
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public string DateDuJour { get; set; }

    }

    #region All Class public


    #endregion
}