using System;

namespace CercleRoyalEscrimeTournaisien
{
    [Serializable]
    public class TableListeTireursData
    {
        public TableListeTireursData()
        {
            Prenom = string.Empty;
            Nom = string.Empty;
        }

        public string Periode { get; set; }
        public string GuidTireur { get; set; }
        public int Index { get; set; }
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public string Birthdate { get; set; }
        public string DayMercredi { get; set; }
        public string DayVendredi { get; set; }
        public string DayDimanche { get; set; }
        public string DateFinDEscrime { get; set; }
        public bool TireurSelected { get; set; }
        public string EmailPropre { get; set; }
        public string EmailPere { get; set; }
        public string EmailMere { get; set; }
        public string NomPere { get; set; }
        public string NomMere { get; set; }
        public string TelephonePropre { get; set; }
        public string TelephoneMere { get; set; }
        public string TelephonePere { get; set; }
        public string FicheSignaletiqueUrl { get; set; }
        public string PaiementsEffectues { get; set; }
        public string SeancesGratuites { get; set; }
        public bool IsCotisationAnnuelle { get; set; }
        public bool IsCotisationCarte1 { get; set; }
        public bool IsCotisationCarte2 { get; set; }
        public bool IsCotisationCarte3 { get; set; }
        public bool IsCotisationCarte4 { get; set; }
        public bool IsCotisationCarte5 { get; set; }
        public bool IsCotisationCarte6 { get; set; }

        public bool IsCotisationEnOrdre { get; set; }
        public bool IsLocationMaterielEnOrdre { get; set; }
        public bool IsFicheSignaletiqueEnOrdre { get; set; }
        public bool IsChaussettesPayeesEnOrdre { get; set; }
        public bool IsTeeShirtsPayeesEnOrdre { get; set; }
        public bool IsMaterielLoue { get; set; }
    }
}