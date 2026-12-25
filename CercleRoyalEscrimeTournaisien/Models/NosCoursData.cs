using System;

namespace CercleRoyalEscrimeTournaisien
{
    [Serializable]
    public class NosCoursData
    {
        public string Sujet { get; set; }
        public string Date { get; set; }
        public string ForWhoBelongVideo { get; set; }
        public string Url1 { get; set; }
        public string Url2 { get; set; }        
    }
}