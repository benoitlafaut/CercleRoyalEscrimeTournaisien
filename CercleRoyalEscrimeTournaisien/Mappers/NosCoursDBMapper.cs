using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.WebPages;

namespace CercleRoyalEscrimeTournaisien.Mappers
{
    [Serializable]
    public class NosCoursDBMapper
    {    
        public List<NosCoursData> GetTableNosCoursData(HttpServerUtilityBase serverTmp  )
        {
            List<NosCoursData> nosCoursDatas = new List<NosCoursData>() { };

            var path = serverTmp.MapPath("/App_Data/NosCours.accdb");
            string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Mode=Read;Persist Security Info=True";

            string mySelectQuery = "SELECT * FROM TableNosCours";

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(mySelectQuery, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            nosCoursDatas.Add(new NosCoursData()
                            {
                                Sujet = reader["Sujet"] as string ?? string.Empty,
                                Date = reader["Date"] as string ?? string.Empty,
                                Url1 = reader["Url1"] as string ?? string.Empty,
                                Url2 = reader["Url2"] as string ?? string.Empty,
                                ForWhoBelongVideo = reader["ForWhoBelongVideo"] as string ?? string.Empty
                               
                            });
                        }
                    }
                }
            }

            
            return nosCoursDatas.OrderBy(t => t.Date).ToList();
        }       
    }
}