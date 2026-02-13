using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class SearchTermQuery
    {
        public ScaleInsightsDb Db { get; }

        public SearchTermQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        private List<SearchTerm> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `kw_search_term_performance`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByAsin(string asin, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `kw_search_term_performance` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " ORDER BY `date` DESC LIMIT 1";
            var result = ReadAll(cmd.ExecuteReader());
            if (result.Count() > 0)
            {
                return result.First().date;
            }
            else
            {
                return null;
            }
        }

        public List<SearchTerm> GetHistoricalData(string fromDate, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `kw_search_term_performance` WHERE `date` >= '" + fromDate + "' AND `store_id` = " + storeId.ToString() + " ORDER BY `date` DESC";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        private List<SearchTerm> ReadAll(DbDataReader reader)
        {
            var data = new List<SearchTerm>();
            using (reader)
            {
                while (reader.Read())
                {
                    var item = new SearchTerm
                    {
                        id = reader.GetInt32(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2),
                        sponsored = reader.IsDBNull(3) ? null : reader.GetString(3),
                        search_term = reader.IsDBNull(4) ? null : reader.GetString(4),
                        impressions = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                        clicks = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                        orders = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7),
                        units = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                        spend = reader.IsDBNull(9) ? (decimal?)null : reader.GetDecimal(9),
                        sales = reader.IsDBNull(10) ? (decimal?)null : reader.GetDecimal(10),
                        click_through_rate = reader.IsDBNull(11) ? (decimal?)null : reader.GetDecimal(11),
                        cost_per_click = reader.IsDBNull(12) ? (decimal?)null : reader.GetDecimal(12),
                        cost_per_order = reader.IsDBNull(13) ? (decimal?)null : reader.GetDecimal(13),
                        conversion = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14),
                        acos = reader.IsDBNull(15) ? (decimal?)null : reader.GetDecimal(15),
                        roas = reader.IsDBNull(16) ? (decimal?)null : reader.GetDecimal(16),
                        profit = reader.IsDBNull(17) ? (decimal?)null : reader.GetDecimal(17),
                        break_even_bid = reader.IsDBNull(18) ? (decimal?)null : reader.GetDecimal(18),
                        added_date = reader.GetDateTime(19)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
