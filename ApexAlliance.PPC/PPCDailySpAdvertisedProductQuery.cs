using ApexAlliance.DBs;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.PPC
{
    public class PPCDailySpAdvertisedProductQuery
    {
        public BizrepDb Db { get; }

        public PPCDailySpAdvertisedProductQuery(BizrepDb db)
        {
            Db = db;
        }

        public async Task<string?> GetLastInsertedDateByUserId(int userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `ppc_daily_sp_advertised_product_DEV` WHERE `user_id` = @userId ORDER BY `date` DESC LIMIT 1";
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@userId",
                DbType = System.Data.DbType.Int32,
                Value = userId
            });
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            if (result.Count() > 0 && result.First().date.HasValue)
            {
                return result.First().date.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                return null;
            }
        }

        private async Task<List<PPCDailySpAdvertisedProduct>> ReadAllAsync(DbDataReader reader)
        {
            var data = new List<PPCDailySpAdvertisedProduct>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var item = new PPCDailySpAdvertisedProduct(Db)
                    {
                        date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                        portfolio_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                        currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                        campaign_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                        ad_group_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                        advertised_sku = reader.IsDBNull(5) ? null : reader.GetString(5),
                        advertised_asin = reader.IsDBNull(6) ? null : reader.GetString(6),
                        impressions = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7),
                        clicks = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                        click_thru_rate_ctr = reader.IsDBNull(9) ? (float?)null : reader.GetFloat(9),
                        cost_per_click_cpc = reader.IsDBNull(10) ? (float?)null : reader.GetFloat(10),
                        spend = reader.IsDBNull(11) ? (float?)null : reader.GetFloat(11),
                        seven_day_total_sales = reader.IsDBNull(12) ? (float?)null : reader.GetFloat(12),
                        total_advertising_cost_of_sales_acos = reader.IsDBNull(13) ? (float?)null : reader.GetFloat(13),
                        total_return_on_advertising_spend_roas = reader.IsDBNull(14) ? (float?)null : reader.GetFloat(14),
                        seven_day_total_orders = reader.IsDBNull(15) ? (int?)null : reader.GetInt32(15),
                        seven_day_total_units = reader.IsDBNull(16) ? (int?)null : reader.GetInt32(16),
                        seven_day_conversion_rate = reader.IsDBNull(17) ? (float?)null : reader.GetFloat(17),
                        seven_day_advertised_sku_units = reader.IsDBNull(18) ? (int?)null : reader.GetInt32(18),
                        seven_day_other_sku_units = reader.IsDBNull(19) ? (int?)null : reader.GetInt32(19),
                        seven_day_advertised_sku_sales = reader.IsDBNull(20) ? (float?)null : reader.GetFloat(20),
                        seven_day_other_sku_sales = reader.IsDBNull(21) ? (float?)null : reader.GetFloat(21),
                        user_id = reader.IsDBNull(22) ? (int?)null : reader.GetInt32(22),
                        date_added = reader.IsDBNull(23) ? (DateTime?)null : reader.GetDateTime(23)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
