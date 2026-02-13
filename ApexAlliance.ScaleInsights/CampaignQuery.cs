using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class CampaignQuery
    {
        public ScaleInsightsDb Db { get; }

        public CampaignQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        private List<Campaign> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `campaign`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByAsin(string asin, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `campaign` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " ORDER BY `date` DESC LIMIT 1";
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

        private List<Campaign> ReadAll(DbDataReader reader)
        {
            var data = new List<Campaign>();
            using (reader)
            {
                while (reader.Read())
                {
                    var item = new Campaign()
                    {
                        id = reader.GetInt32(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2),
                        acos = reader.IsDBNull(3) ? (decimal?)null : reader.GetDecimal(3),
                        budget = reader.IsDBNull(4) ? (decimal?)null : reader.GetDecimal(4),
                        campaign_id = reader.IsDBNull(5) ? null : reader.GetString(5),
                        campaign_name = reader.IsDBNull(6) ? null : reader.GetString(6),
                        click_through_rate = reader.IsDBNull(7) ? (decimal?)null : reader.GetDecimal(7),
                        clicks = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                        conversion = reader.IsDBNull(9) ? (decimal?)null : reader.GetDecimal(9),
                        cost_per_click = reader.IsDBNull(10) ? (decimal?)null : reader.GetDecimal(10),
                        impressions = reader.IsDBNull(11) ? (int?)null : reader.GetInt32(11),
                        orders = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12),
                        roas = reader.IsDBNull(13) ? (decimal?)null : reader.GetDecimal(13),
                        sales = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14),
                        spent = reader.IsDBNull(15) ? (decimal?)null : reader.GetDecimal(15),
                        sponsored_type = reader.IsDBNull(16) ? (int?)null : reader.GetInt32(16),
                        sponsored_type_text = reader.IsDBNull(17) ? null : reader.GetString(17),
                        state = reader.IsDBNull(18) ? null : reader.GetString(18),
                        type = reader.IsDBNull(19) ? null : reader.GetString(19),
                        units = reader.IsDBNull(20) ? (int?)null : reader.GetInt32(20),
                        added_date = reader.GetDateTime(21)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
