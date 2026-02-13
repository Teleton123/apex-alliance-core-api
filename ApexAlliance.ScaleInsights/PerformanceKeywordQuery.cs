using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class PerformanceKeywordQuery
    {
        public ScaleInsightsDb Db { get; }

        public PerformanceKeywordQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        private List<PerformanceKeyword> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `kw_performance`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByAsin(string asin, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `kw_performance` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " ORDER BY `date` DESC LIMIT 1";
            var result = ReadAll(cmd.ExecuteReader());
            if(result.Count() > 0)
            {
                return result.First().date;
            }
            else
            {
                return null;
            }
        }

        private List<PerformanceKeyword> ReadAll(DbDataReader reader)
        {
            var data = new List<PerformanceKeyword>();
            using (reader)
            {
                while(reader.Read())
                {
                    var item = new PerformanceKeyword()
                    {
                        id = reader.GetInt32(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2),
                        type = reader.IsDBNull(3) ? null : reader.GetString(3),
                        campaign = reader.IsDBNull(4) ? null : reader.GetString(4),
                        ad_group = reader.IsDBNull(5) ? null : reader.GetString(5),
                        keyword = reader.IsDBNull(6) ? null : reader.GetString(6),
                        state = reader.IsDBNull(7) ? null : reader.GetString(7),
                        match = reader.IsDBNull(8) ? null : reader.GetString(8),
                        impressions = reader.IsDBNull(9) ? (int?)null : reader.GetInt32(9),
                        clicks = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10),
                        orders = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11),
                        units = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12),
                        sales = reader.IsDBNull(13) ? (decimal?)null : reader.GetDecimal(13),
                        conversion = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14),
                        spend = reader.IsDBNull(15) ? (decimal?)null : reader.GetDecimal(15),
                        cost_per_click = reader.IsDBNull(16) ? (decimal?)null : reader.GetDecimal(16),
                        click_through_rate = reader.IsDBNull(17) ? (decimal?)null : reader.GetDecimal(17),
                        acos = reader.IsDBNull(18) ? (decimal?)null : reader.GetDecimal(18),
                        roas = reader.IsDBNull(19) ? (decimal?)null : reader.GetDecimal(19),
                        profit = reader.IsDBNull(20) ? (decimal?)null : reader.GetDecimal(20),
                        current_bid = reader.IsDBNull(21) ? (decimal?)null : reader.GetDecimal(21),
                        break_even_bid = reader.IsDBNull(22) ? (decimal?)null : reader.GetDecimal(22),
                        added_date = reader.GetDateTime(23)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
