using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.DataRova
{
    public class DataRovaKeywordDbModel
    {
        public int id { get; set; }
        public int project_id { get; set; }
        public string latest_week_date { get; set; }
        public int? asinsInTop10 { get; set; }
        public int? clicks { get; set; }
        public decimal? conv_rate { get; set; }
        public int? daily_giveaway { get; set; }
        public decimal? four_week { get; set; }
        public string keyword { get; set; }
        public long? organic_rank { get; set; }
        public int? sales { get; set; }
        public decimal? sales_dist { get; set; }
        public long? sponsored_rank { get; set; }
        public string top_asin { get; set; }
        public decimal? top_asin_conv_rate { get; set; }
        public int? top_asin_weekly_clicks { get; set; }
        public int? top_asin_weekly_sales { get; set; }

        public DataRovaDb Db { get; set; }

        public DataRovaKeywordDbModel() { }

        public DataRovaKeywordDbModel(DataRovaDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<DataRovaKeywordDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO keywords_L4w (
                `project_id`,
                `latest_week_date`,
                `asinsInTop10`,
                `clicks`,
                `conv_rate`,
                `daily_giveaway`,
                `four_week`,
                `keyword`,
                `organic_rank`,
                `sales`,
                `sales_dist`,
                `sponsored_rank`,
                `top_asin`,
                `top_asin_conv_rate`,
                `top_asin_weekly_clicks`,
                `top_asin_weekly_sales`
            ) VALUES ");

            data.ForEach((item) =>
            {
                string keyword = item.keyword;
                if (!string.IsNullOrEmpty(keyword) && keyword.EndsWith(@"\"))
                {
                    keyword = keyword.Replace(@"\", @"\\");
                }
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15})",
                    DataHelpers.GetInt32(item.project_id),
                    DataHelpers.GetString(item.latest_week_date),
                    DataHelpers.GetInt32(item.asinsInTop10),
                    DataHelpers.GetInt32(item.clicks),
                    DataHelpers.GetDecimal(conv_rate),
                    DataHelpers.GetInt32(item.daily_giveaway),
                    DataHelpers.GetDecimal(item.four_week),
                    DataHelpers.GetString(keyword),
                    DataHelpers.GetInt64(item.organic_rank),
                    DataHelpers.GetInt32(item.sales),
                    DataHelpers.GetDecimal(item.sales_dist),
                    DataHelpers.GetInt64(item.sponsored_rank),
                    DataHelpers.GetString(item.top_asin),
                    DataHelpers.GetDecimal(item.top_asin_conv_rate),
                    DataHelpers.GetInt32(item.top_asin_weekly_clicks),
                    DataHelpers.GetInt32(item.top_asin_weekly_sales)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `project_id`=VALUES(`project_id`),
                    `latest_week_date`=VALUES(`latest_week_date`),
                    `asinsInTop10`=VALUES(`asinsInTop10`),
                    `clicks`=VALUES(`clicks`),
                    `conv_rate`=VALUES(`conv_rate`),
                    `daily_giveaway`=VALUES(`daily_giveaway`),
                    `four_week`=VALUES(`four_week`),
                    `keyword`=VALUES(`keyword`),
                    `organic_rank`=VALUES(`organic_rank`),
                    `sales`=VALUES(`sales`),
                    `sales_dist`=VALUES(`sales_dist`),
                    `sponsored_rank`=VALUES(`sponsored_rank`),
                    `top_asin`=VALUES(`top_asin`),
                    `top_asin_conv_rate`=VALUES(`top_asin_conv_rate`),
                    `top_asin_weekly_clicks`=VALUES(`top_asin_weekly_clicks`),
                    `top_asin_weekly_sales`=VALUES(`top_asin_weekly_sales`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
