using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class SalesTrendQuery
    {
        public ScaleInsightsDb Db { get; }

        public SalesTrendQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        public List<SalesTrend> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `sales_trend`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByAsin(string asin, int storeId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `sales_trend` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " ORDER BY `date` DESC LIMIT 1";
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

        private List<SalesTrend> ReadAll(DbDataReader reader)
        {
            var data = new List<SalesTrend>();
            using (reader)
            {
                while (reader.Read())
                {
                    var item = new SalesTrend()
                    {
                        id = reader.GetInt32(0),
                        asin = reader.GetString(1),
                        date = reader.GetString(2),
                        referral_fees = reader.IsDBNull(3) ? (decimal?)null : reader.GetDecimal(3),
                        fulfillment_fees = reader.IsDBNull(4) ? (decimal?)null : reader.GetDecimal(4),
                        cost_of_goods = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5),
                        payout = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6),
                        profits = reader.IsDBNull(7) ? (decimal?)null : reader.GetDecimal(7),
                        roi = reader.IsDBNull(8) ? (decimal?)null : reader.GetDecimal(8),
                        margin = reader.IsDBNull(9) ? (decimal?)null : reader.GetDecimal(9),
                        sales = reader.IsDBNull(10) ? (decimal?)null : reader.GetDecimal(10),
                        refund_cost = reader.IsDBNull(11) ? (decimal?)null : reader.GetDecimal(11),
                        ppc_cost = reader.IsDBNull(12) ? (decimal?)null : reader.GetDecimal(12),
                        promotion_value = reader.IsDBNull(13) ? (decimal?)null : reader.GetDecimal(13),
                        vat = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14),
                        orders = reader.IsDBNull(15) ? (int?)null : reader.GetInt32(15),
                        units = reader.IsDBNull(16) ? (int?)null : reader.GetInt32(16),
                        organic_units = reader.IsDBNull(17) ? (int?)null : reader.GetInt32(17),
                        sessions = reader.IsDBNull(18) ? (int?)null : reader.GetInt32(18),
                        conversions = reader.IsDBNull(19) ? (decimal?)null : reader.GetDecimal(19),
                        unit_session = reader.IsDBNull(20) ? (decimal?)null : reader.GetDecimal(20),
                        ppc_sales_percent = reader.IsDBNull(21) ? (decimal?)null : reader.GetDecimal(21),
                        ppc_orders = reader.IsDBNull(22) ? (int?)null : reader.GetInt32(22),
                        ppc_units = reader.IsDBNull(23) ? (int?)null : reader.GetInt32(23),
                        ppc_sales = reader.IsDBNull(24) ? (decimal?)null : reader.GetDecimal(24),
                        ppc_impressions = reader.IsDBNull(25) ? (int?)null : reader.GetInt32(25),
                        ppc_clicks = reader.IsDBNull(26) ? (int?)null : reader.GetInt32(26),
                        cost_per_click = reader.IsDBNull(27) ? (decimal?)null : reader.GetDecimal(27),
                        ppc_conversions = reader.IsDBNull(28) ? (decimal?)null : reader.GetDecimal(28),
                        acos = reader.IsDBNull(29) ? (decimal?)null : reader.GetDecimal(29),
                        tacos = reader.IsDBNull(30) ? (decimal?)null : reader.GetDecimal(30),
                        promotions = reader.IsDBNull(31) ? (int?)null : reader.GetInt32(31),
                        avg_sales_price = reader.IsDBNull(32) ? (decimal?)null : reader.GetDecimal(32),
                        refunds = reader.IsDBNull(33) ? (int?)null : reader.GetInt32(33),
                        added_date = reader.GetDateTime(34)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
