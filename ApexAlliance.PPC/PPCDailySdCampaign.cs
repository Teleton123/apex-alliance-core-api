using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.PPC
{
    public class PPCDailySdCampaign
    {
        public DateTime? date { get; set; }
        public string status { get; set; }
        public string currency { get; set; }
        public float? budget { get; set; }
        public string campaign_name { get; set; }
        public string cost_type { get; set; }
        public int? impressions { get; set; }
        public int? viewable_impressions { get; set; }
        public int? clicks { get; set; }
        public float? click_thru_rate_ctr { get; set; }
        public float? spend { get; set; }
        public float? cost_per_click_cpc { get; set; }
        public float? cost_per_1000_viewable_impressions_vcpm { get; set; }
        public float? total_advertising_cost_of_sales_acos { get; set; }
        public float? total_return_on_advertising_spend_roas { get; set; }
        public int? fourteen_day_total_orders { get; set; }
        public int? fourteen_day_total_units { get; set; }
        public float? fourteen_day_total_sales { get; set; }
        public float? fourteen_day_conversion_rate { get; set; }
        public int? fourteen_day_new_to_brand_orders { get; set; }
        public float? fourteen_day_new_to_brand_sales { get; set; }
        public int? fourteen_day_new_to_brand_units { get; set; }
        public int? user_id { get; set; }
        public DateTime? date_added { get; set; }

        public BizrepDb Db { get; set; }

        public PPCDailySdCampaign()
        {
        }

        public PPCDailySdCampaign(BizrepDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<PPCDailySdCampaign> items)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder(
                @"INSERT INTO ppc_daily_sd_campaign_DEV
                (
                    date,
                    status,
                    currency,
                    budget,
                    campaign_name,
                    cost_type,
                    impressions,
                    viewable_impressions,
                    clicks,
                    click_thru_rate_ctr,
                    spend,
                    cost_per_click_cpc,
                    cost_per_1000_viewable_impressions_vcpm,
                    total_advertising_cost_of_sales_acos,
                    total_return_on_advertising_spend_roas,
                    14_day_total_orders,
                    14_day_total_units,
                    14_day_total_sales,
                    14_day_conversion_rate,
                    14_day_new_to_brand_orders,
                    14_day_new_to_brand_sales,
                    14_day_new_to_brand_units,
                    user_id,
                    date_added
                ) VALUES "
            );

            List<string> rows = new List<string>();
            items.ForEach((item) => {
                rows.Add(string.Format("('{0}','{1}','{2}',{3},'{4}','{5}',{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},'{23}')",
                    item.date.Value.ToString("yyyy-MM-dd"),
                    item.status ?? "NULL",
                    item.currency ?? "NULL",
                    item.budget != null ? item.budget.ToString() : "NULL",
                    !string.IsNullOrEmpty(item.campaign_name) ? Regex.Replace(item.campaign_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : "NULL",
                    item.cost_type ?? "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.viewable_impressions != null ? item.viewable_impressions.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.click_thru_rate_ctr != null ? item.click_thru_rate_ctr.ToString() : "NULL",
                    item.spend != null ? item.spend.ToString() : "NULL",
                    item.cost_per_click_cpc != null ? item.cost_per_click_cpc.ToString() : "NULL",
                    item.cost_per_1000_viewable_impressions_vcpm != null ? item.cost_per_1000_viewable_impressions_vcpm.ToString() : "NULL",
                    item.total_advertising_cost_of_sales_acos != null ? item.total_advertising_cost_of_sales_acos.ToString() : "NULL",
                    item.total_return_on_advertising_spend_roas != null ? item.total_return_on_advertising_spend_roas.ToString() : "NULL",
                    item.fourteen_day_total_orders != null ? item.fourteen_day_total_orders.ToString() : "NULL",
                    item.fourteen_day_total_units != null ? item.fourteen_day_total_units.ToString() : "NULL",
                    item.fourteen_day_total_sales != null ? item.fourteen_day_total_sales.ToString() : "NULL",
                    item.fourteen_day_conversion_rate != null ? item.fourteen_day_conversion_rate.ToString() : "NULL",
                    item.fourteen_day_new_to_brand_orders != null ? item.fourteen_day_new_to_brand_orders.ToString() : "NULL",
                    item.fourteen_day_new_to_brand_sales != null ? item.fourteen_day_new_to_brand_sales.ToString() : "NULL",
                    item.fourteen_day_new_to_brand_units != null ? item.fourteen_day_new_to_brand_units.ToString() : "NULL",
                    item.user_id.ToString(),
                    item.date_added.Value.ToString("yyyy-MM-dd")));
            });

            sCommand.Append(string.Join(",", rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteDataForLastWeek(int userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "DELETE FROM ppc_daily_sd_campaign_DEV WHERE `date` > '" + DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd") + "' AND `user_id` = " + userId.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
