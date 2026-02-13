using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class Campaign
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string date { get; set; }
        public decimal? acos { get; set; }
        public decimal? budget { get; set; }
        public string campaign_id { get; set; }
        public string campaign_name { get; set; }
        public decimal? click_through_rate { get; set; }
        public int? clicks { get; set; }
        public decimal? conversion { get; set; }
        public decimal? cost_per_click { get; set; }
        public int? impressions { get; set; }
        public int? orders { get; set; }
        public decimal? roas { get; set; }
        public decimal? sales { get; set; }
        public decimal? spent { get; set; }
        public int? sponsored_type { get; set; }
        public string sponsored_type_text { get; set; }
        public string state { get; set; }
        public string type { get; set; }
        public int? units { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public Campaign() { }

        public Campaign(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Campaign> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `campaign` (
                `asin`,
                `date`,
                `acos`,
                `budget`,
                `campaign_id`,
                `campaign_name`,
                `click_through_rate`,
                `clicks`,
                `conversion`,
                `cost_per_click`,
                `impressions`,
                `orders`,
                `roas`,
                `sales`,
                `spent`,
                `sponsored_type`,
                `sponsored_type_text`,
                `state`,
                `type`,
                `units`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20})",
                    item.asin,
                    DateTime.Parse(item.date).ToString("yyyy-MM-dd"),
                    item.acos != null ? item.acos.ToString() : "NULL",
                    item.budget != null ? item.budget.ToString() : "NULL",
                    item.campaign_id != null ? "'" + item.campaign_id.ToString() + "'" : "NULL",
                    !string.IsNullOrEmpty(item.campaign_name) ? "'" + Regex.Replace(item.campaign_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    item.click_through_rate != null ? item.click_through_rate.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.conversion != null ? item.conversion.ToString() : "NULL",
                    item.cost_per_click != null ? item.cost_per_click.ToString() : "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.orders != null ? item.orders.ToString() : "NULL",
                    item.roas != null ? item.roas.ToString() : "NULL",
                    item.sales != null ? item.sales.ToString() : "NULL",
                    item.spent != null ? item.spent.ToString() : "NULL",
                    item.sponsored_type != null ? item.sponsored_type.ToString() : "NULL",
                    !string.IsNullOrEmpty(item.sponsored_type_text) ? "'" + item.sponsored_type_text.ToString() + "'" : "NULL",
                    !string.IsNullOrEmpty(item.state) ? "'" + item.state.ToString() + "'" : "NULL",
                    !string.IsNullOrEmpty(item.type) ? "'" + item.type.ToString() + "'" : "NULL",
                    item.units != null ? item.units.ToString() : "NULL",
                    item.store_id != null ? item.store_id.ToString() : "NULL"));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public void DeleteDataForLastSevenDays(string asin, int storeId)
        {
            var date = DateTime.Now.AddDays(-1);
            var datesToDeleteData = new List<string>();
            while (datesToDeleteData.Count() <= 7)
            {
                var dateString = "'" + date.ToString("yyyy-MM-dd") + "'";
                datesToDeleteData.Add(dateString);
                date = date.AddDays(-1);
            }

            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append("DELETE FROM `campaign` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " AND `date` IN (");
            sCommand.Append(string.Join(", ", datesToDeleteData));
            sCommand.Append(")");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
