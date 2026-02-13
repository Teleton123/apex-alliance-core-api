using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.PPC
{
    public class PPCDailySpAdvertisedProduct
    {
        public DateTime? date { get; set; }
        public string portfolio_name { get; set; }
        public string currency { get; set; }
        public string campaign_name { get; set; }
        public string ad_group_name { get; set; }
        public string advertised_sku { get; set; }
        public string advertised_asin { get; set; }
        public int? impressions { get; set; }
        public int? clicks { get; set; }
        public float? click_thru_rate_ctr { get; set; }
        public float? cost_per_click_cpc { get; set; }
        public float? spend { get; set; }
        public float? seven_day_total_sales { get; set; }
        public float? total_advertising_cost_of_sales_acos { get; set; }
        public float? total_return_on_advertising_spend_roas { get; set; }
        public int? seven_day_total_orders { get; set; }
        public int? seven_day_total_units { get; set; }
        public float? seven_day_conversion_rate { get; set; }
        public int? seven_day_advertised_sku_units { get; set; }
        public int? seven_day_other_sku_units { get; set; }
        public float? seven_day_advertised_sku_sales { get; set; }
        public float? seven_day_other_sku_sales { get; set; }
        public int? user_id { get; set; }
        public DateTime? date_added { get; set; }

        public BizrepDb Db { get; set; }

        public PPCDailySpAdvertisedProduct()
        {
        }

        public PPCDailySpAdvertisedProduct(BizrepDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<PPCDailySpAdvertisedProduct> items)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder(
                @"INSERT INTO ppc_daily_sp_advertised_product_DEV 
                (
                    date, 
                    portfolio_name, 
                    currency, 
                    campaign_name, 
                    ad_group_name, 
                    advertised_sku, 
                    advertised_asin, 
                    impressions, 
                    clicks, 
                    click_thru_rate_ctr, 
                    cost_per_click_cpc, 
                    spend, 
                    7_day_total_sales, 
                    total_advertising_cost_of_sales_acos, 
                    total_return_on_advertising_spend_roas, 
                    7_day_total_orders, 
                    7_day_total_units, 
                    7_day_conversion_rate, 
                    7_day_advertised_sku_units, 
                    7_day_other_sku_units, 
                    7_day_advertised_sku_sales, 
                    7_day_other_sku_sales, 
                    user_id, 
                    date_added
                ) VALUES "
            );

            List<string> rows = new List<string>();
            items.ForEach((item) => {
                rows.Add(string.Format("('{0}','{1}','{2}','{3}','{4}','{5}','{6}',{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},'{23}')",
                    item.date.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    !string.IsNullOrEmpty(item.portfolio_name) ? Regex.Replace(item.portfolio_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : "NULL",
                    item.currency ?? "NULL",
                    !string.IsNullOrEmpty(item.campaign_name) ? Regex.Replace(item.campaign_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : "NULL",
                    !string.IsNullOrEmpty(item.ad_group_name) ? Regex.Replace(item.ad_group_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : "NULL",
                    item.advertised_sku ?? "NULL",
                    item.advertised_asin ?? "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.click_thru_rate_ctr != null ? item.click_thru_rate_ctr.ToString() : "NULL",
                    item.cost_per_click_cpc != null ? item.cost_per_click_cpc.ToString() : "NULL",
                    item.spend != null ? item.spend.ToString() : "NULL",
                    item.seven_day_total_sales != null ? item.seven_day_total_sales.ToString() : "NULL",
                    item.total_advertising_cost_of_sales_acos != null ? item.total_advertising_cost_of_sales_acos.ToString() : "NULL",
                    item.total_return_on_advertising_spend_roas != null ? item.total_return_on_advertising_spend_roas.ToString() : "NULL",
                    item.seven_day_total_orders != null ? item.seven_day_total_orders.ToString() : "NULL",
                    item.seven_day_total_units != null ? item.seven_day_total_units.ToString() : "NULL",
                    item.seven_day_conversion_rate != null ? item.seven_day_conversion_rate.ToString() : "NULL",
                    item.seven_day_advertised_sku_units != null ? item.seven_day_advertised_sku_units.ToString() : "NULL",
                    item.seven_day_other_sku_units != null ? item.seven_day_other_sku_units.ToString() : "NULL",
                    item.seven_day_advertised_sku_sales != null ? item.seven_day_advertised_sku_sales.ToString() : "NULL",
                    item.seven_day_other_sku_sales != null ? item.seven_day_other_sku_sales.ToString() : "NULL",
                    item.user_id.ToString(),
                    item.date_added.Value.ToString("yyyy-MM-dd HH:mm:ss")));
            });
            sCommand.Append(string.Join(",", rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteDataForLastWeek(int userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"DELETE FROM ppc_daily_sp_advertised_product_DEV WHERE `date` > '" + DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd") + "' AND `user_id` = " + userId.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
