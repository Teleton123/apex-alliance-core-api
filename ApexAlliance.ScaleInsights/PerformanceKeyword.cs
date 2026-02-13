using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class PerformanceKeyword
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string date { get; set; }
        public string type { get; set; }
        public string campaign { get; set; }
        public string ad_group { get; set; }
        public string keyword { get; set; }
        public string state { get; set; }
        public string match { get; set; }
        public int? impressions { get; set; }
        public int? clicks { get; set; }
        public int? orders { get; set; }
        public int? units { get; set; }
        public decimal? sales { get; set; }
        public decimal? conversion { get; set; }
        public decimal? spend { get; set; }
        public decimal? cost_per_click { get; set; }
        public decimal? click_through_rate { get; set; }
        public decimal? acos { get; set; }
        public decimal? roas { get; set; }
        public decimal? profit { get; set; }
        public decimal? current_bid { get; set; }
        public decimal? break_even_bid { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public PerformanceKeyword() { }

        public PerformanceKeyword(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<PerformanceKeyword> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `kw_performance` (
                `asin`,
                `date`,
                `type`,
                `campaign`,
                `ad_group`,
                `keyword`,
                `state`,
                `match`,
                `impressions`,
                `clicks`,
                `orders`,
                `units`,
                `sales`,
                `conversion`,
                `spend`,
                `cost_per_click`,
                `click_through_rate`,
                `acos`,
                `roas`,
                `profit`,
                `current_bid`,
                `break_even_bid`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22})",
                    item.asin,
                    DateTime.Parse(item.date).ToString("yyyy-MM-dd"),
                    item.type,
                    Regex.Replace(item.campaign.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    Regex.Replace(item.ad_group.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    Regex.Replace(item.keyword.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.state,
                    item.match != null ? "'" + item.match.ToString() + "'" : "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.orders != null ? item.orders.ToString() : "NULL",
                    item.units != null ? item.units.ToString() : "NULL",
                    item.sales != null ? item.sales.ToString() : "NULL",
                    item.conversion != null ? item.conversion.ToString() : "NULL",
                    item.spend != null ? item.spend.ToString() : "NULL",
                    item.cost_per_click != null ? item.cost_per_click.ToString() : "NULL",
                    item.click_through_rate != null ? item.click_through_rate.ToString() : "NULL",
                    item.acos != null ? item.acos.ToString() : "NULL",
                    item.roas != null ? item.roas.ToString() : "NULL",
                    item.profit != null ? item.profit.ToString() : "NULL",
                    item.current_bid != null ? item.current_bid.ToString() : "NULL",
                    item.break_even_bid != null ? item.break_even_bid.ToString() : "NULL",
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
            sCommand.Append("DELETE FROM `kw_performance` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " AND `date` IN (");
            sCommand.Append(string.Join(", ", datesToDeleteData));
            sCommand.Append(")");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
