using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.EcomAnalytics
{
    public class KeywordTrendQuery
    {
        public EcomAnalyticsDb Db { get; }

        public KeywordTrendQuery(EcomAnalyticsDb db)
        {
            Db = db;
        }

        public List<KeywordTrend> GetLastDatesInDatabase()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "select kt.keyword, kt.asin, kt.`date` from keyword_trend kt where `date` = (SELECT MAX(kt2.`date`) FROM keyword_trend kt2 where kt2.keyword = kt.keyword AND kt2.asin = kt.asin)";
            var result = ReadAll(cmd.ExecuteReader());
            if (result.Count() > 0)
            {
                return result;
            }
            else
            {
                return new List<KeywordTrend>();
            }
        }

        private List<KeywordTrend> ReadAll(DbDataReader reader)
        {
            var data = new List<KeywordTrend>();
            using (reader)
            {
                while (reader.Read())
                {
                    var item = new KeywordTrend()
                    {
                        keyword = reader.GetString(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
