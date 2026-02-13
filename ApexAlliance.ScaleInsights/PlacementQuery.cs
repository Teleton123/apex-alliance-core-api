using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class PlacementQuery
    {
        public ScaleInsightsDb Db { get; }

        public PlacementQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        public List<Placement> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `placements`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByAsin(string asin, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `placements` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " ORDER BY `date` DESC LIMIT 1";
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

        private List<Placement> ReadAll(DbDataReader reader)
        {
            var data = new List<Placement>();

            using (reader)
            {
                while (reader.Read())
                {
                    var item = new Placement()
                    {
                        id = reader.GetInt32(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2),
                        campaign_id = reader.IsDBNull(3) ? null : reader.GetString(3),
                        campaign_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                        state = reader.IsDBNull(5) ? null : reader.GetString(5),
                        type = reader.IsDBNull(6) ? null : reader.GetString(6),
                        placement_type = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7),
                        placement = reader.IsDBNull(8) ? null : reader.GetString(8),
                        impressions = reader.IsDBNull(9) ? (int?)null : reader.GetInt32(9),
                        clicks = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10),
                        sales = reader.IsDBNull(11) ? (decimal?)null : reader.GetDecimal(11),
                        spent = reader.IsDBNull(12) ? (decimal?)null : reader.GetDecimal(12),
                        orders = reader.IsDBNull(13) ? (int?)null : reader.GetInt32(13),
                        units = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                        acos = reader.IsDBNull(15) ? (decimal?)null : reader.GetDecimal(15),
                        conversion = reader.IsDBNull(16) ? (decimal?)null : reader.GetDecimal(16),
                        cost_per_click = reader.IsDBNull(17) ? (decimal?)null : reader.GetDecimal(17),
                        click_through_rate = reader.IsDBNull(18) ? (decimal?)null : reader.GetDecimal(18),
                        roas = reader.IsDBNull(19) ? (decimal?)null : reader.GetDecimal(19),
                        added_date = reader.GetDateTime(20)
                    };
                    data.Add(item);
                }
            }

            return data;
        }
    }
}
