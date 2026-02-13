using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.BrandAnalytics
{
    public class BaWeeklyData
    {
        public string asin { get; set; }
        public DateTime end_date_of_week { get; set; }
        public string week_number { get; set; }
        public string year { get; set; }
        public string query { get; set; }
        public int? query_rank { get; set; }
        public int? query_volume { get; set; }
        public int? impressions { get; set; }
        public int? count_impressions { get; set; }
        public float? share_impressions_percentage { get; set; }
        public int? clicks { get; set; }
        public float? click_rate_percentage { get; set; }
        public int? count_clicks { get; set; }
        public float? share_clicks_percentage { get; set; }
        public int? cart_adds { get; set; }
        public float? cart_add_rate_percentage { get; set; }
        public int? count_cart_adds { get; set; }
        public float? share_cart_adds_percentage { get; set; }
        public int? purchases { get; set; }
        public float? purchase_rate_percentage { get; set; }
        public int? count_purchases { get; set; }
        public float? share_purchases_percentage { get; set; }
        public DateTime date_added { get; set; }

        public ReferenceDb Db { get; set; }

        public BaWeeklyData() { }

        public BaWeeklyData(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<BaWeeklyData> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO ba_weekly_asin_search_query_data (
                `asin`,
                `end_date_of_week`,
                `week_number`,
                `year`,
                `query`,
                `query_rank`,
                `query_volume`,
                `impressions`,
                `count_impressions`,
                `share_impressions_percentage`,
                `clicks`,
                `click_rate_percentage`,
                `count_clicks`,
                `share_clicks_percentage`,
                `cart_adds`,
                `cart_add_rate_percentage`,
                `count_cart_adds`,
                `share_cart_adds_percentage`,
                `purchases`,
                `purchase_rate_percentage`,
                `count_purchases`,
                `share_purchases_percentage`
            ) VALUES ");

            data.ForEach((item) => {
                if (!item.query.EndsWith(@"\"))
                {
                    Rows.Add(string.Format("('{0}', '{1}', '{2}', '{3}', '{4}', {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21})",
                    item.asin,
                    item.end_date_of_week.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.week_number,
                    item.year,
                    Regex.Replace(item.query.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.query_rank != null ? item.query_rank.ToString() : "NULL",
                    item.query_volume != null ? item.query_volume.ToString() : "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.count_impressions != null ? item.count_impressions.ToString() : "NULL",
                    item.share_impressions_percentage != null ? item.share_impressions_percentage.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.click_rate_percentage != null ? item.click_rate_percentage.ToString() : "NULL",
                    item.count_clicks != null ? item.count_clicks.ToString() : "NULL",
                    item.share_clicks_percentage != null ? item.share_clicks_percentage.ToString() : "NULL",
                    item.cart_adds != null ? item.cart_adds.ToString() : "NULL",
                    item.cart_add_rate_percentage != null ? item.cart_add_rate_percentage.ToString() : "NULL",
                    item.count_cart_adds != null ? item.count_cart_adds.ToString() : "NULL",
                    item.share_cart_adds_percentage != null ? item.share_cart_adds_percentage.ToString() : "NULL",
                    item.purchases != null ? item.purchases.ToString() : "NULL",
                    item.purchase_rate_percentage != null ? item.purchase_rate_percentage.ToString() : "NULL",
                    item.count_purchases != null ? item.count_purchases.ToString() : "NULL",
                    item.share_purchases_percentage != null ? item.share_purchases_percentage.ToString() : "NULL"));
                }
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `asin`=VALUES(`asin`),
                    `end_date_of_week`=VALUES(`end_date_of_week`),
                    `week_number`=VALUES(`week_number`),
                    `year`=VALUES(`year`),
                    `query`=VALUES(`query`),
                    `query_rank`=VALUES(`query_rank`),
                    `query_volume`=VALUES(`query_volume`),
                    `impressions`=VALUES(`impressions`),
                    `count_impressions`=VALUES(`count_impressions`),
                    `share_impressions_percentage`=VALUES(`share_impressions_percentage`),
                    `clicks`=VALUES(`clicks`),
                    `click_rate_percentage`=VALUES(`click_rate_percentage`),
                    `count_clicks`=VALUES(`count_clicks`),
                    `share_clicks_percentage`=VALUES(`share_clicks_percentage`),
                    `cart_adds`=VALUES(`cart_adds`),
                    `cart_add_rate_percentage`=VALUES(`cart_add_rate_percentage`),
                    `count_cart_adds`=VALUES(`count_cart_adds`),
                    `share_cart_adds_percentage`=VALUES(`share_cart_adds_percentage`),
                    `purchases`=VALUES(`purchases`),
                    `purchase_rate_percentage`=VALUES(`purchase_rate_percentage`),
                    `count_purchases`=VALUES(`count_purchases`),
                    `share_purchases_percentage`=VALUES(`share_purchases_percentage`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
