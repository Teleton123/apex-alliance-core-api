using ApexAlliance.DBs;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.PPC
{
    public class PPCDailySbCampaignQuery
    {
        public BizrepDb Db { get; }

        public PPCDailySbCampaignQuery(BizrepDb db)
        {
            Db = db;
        }

        public async Task<string?> GetLastInsertedDateByUserId(int userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `ppc_daily_sb_campaign_DEV` where `user_id` = @userId ORDER BY `date` DESC LIMIT 1";
            cmd.Parameters.Add(new MySqlParameter { 
                ParameterName = "@userId",
                DbType = System.Data.DbType.Int32,
                Value = userId
            });
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            if(result.Count() > 0 && result.First().date.HasValue)
            {
                return result.First().date.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                return null;
            }
        }

        private async Task<List<PPCDailySbCampaign>> ReadAllAsync(DbDataReader reader)
        {
            var data = new List<PPCDailySbCampaign>();
            using (reader)
            {
                while(await reader.ReadAsync())
                {
                    var item = new PPCDailySbCampaign
                    {
                        date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                        portfolio_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                        currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                        campaign_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                        impressions = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                        clicks = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                        click_thru_rate_ctr = reader.IsDBNull(6) ? (float?)null : reader.GetFloat(6),
                        cost_per_click_cpc = reader.IsDBNull(7) ? (float?)null : reader.GetFloat(7),
                        spend = reader.IsDBNull(8) ? (float?)null : reader.GetFloat(8),
                        total_advertising_cost_of_sales_acos = reader.IsDBNull(9) ? (float?)null : reader.GetFloat(9),
                        total_return_on_advertising_spend_roas = reader.IsDBNull(10) ? (float?)null : reader.GetFloat(10),
                        fourteen_day_total_sales = reader.IsDBNull(11) ? (float?)null : reader.GetFloat(11),
                        fourteen_day_total_orders = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12),
                        fourteen_day_total_units = reader.IsDBNull(13) ? (int?)null : reader.GetInt32(13),
                        fourteen_day_conversion_rate = reader.IsDBNull(14) ? (float?)null : reader.GetFloat(14),
                        fourteen_day_new_to_brand_orders = reader.IsDBNull(15) ? (int?)null : reader.GetInt32(15),
                        fourteen_day_of_orders_new_to_brand = reader.IsDBNull(16) ? (float?)null : reader.GetFloat(16),
                        fourteen_day_new_to_brand_sales = reader.IsDBNull(17) ? (float?)null : reader.GetFloat(17),
                        fourteen_day_of_sales_new_to_brand = reader.IsDBNull(18) ? (float?)null : reader.GetFloat(18),
                        fourteen_day_new_to_brand_units = reader.IsDBNull(19) ? (int?)null : reader.GetInt32(19),
                        fourteen_day_of_units_new_to_brand = reader.IsDBNull(20) ? (float?)null: reader.GetFloat(20),
                        fourteen_day_new_to_brand_order_rate = reader.IsDBNull(21) ? (float?)null : reader.GetFloat(21),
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
