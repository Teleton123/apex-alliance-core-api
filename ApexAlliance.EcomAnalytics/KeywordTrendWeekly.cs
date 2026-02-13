using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.EcomAnalytics
{
    public class KeywordTrendWeekly
    {
        public int id { get; set; }
        public string start_date_of_week { get; set; }
        public string end_date_of_week { get; set; }
        public string keyword { get; set; }
        public int total_clicks { get; set; }
        public int total_sales { get; set; }
        public decimal total_conversion { get; set; }
        public string asin_1 { get; set; }
        public int asin_1_clicks { get; set; }
        public int asin_1_sales { get; set; }
        public decimal asin_1_conversion { get; set; }
        public string asin_2 { get; set; }
        public int asin_2_clicks { get; set; }
        public int asin_2_sales { get; set; }
        public decimal asin_2_conversion { get; set; }
        public string asin_3 { get; set; }
        public int asin_3_clicks { get; set; }
        public int asin_3_sales { get; set; }
        public decimal asin_3_conversion { get; set; }
        public DateTime added_on { get; set; }
        public string asin { get; set; }

        public EcomAnalyticsDb Db { get; set; }

        public KeywordTrendWeekly() { }

        public KeywordTrendWeekly(EcomAnalyticsDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<KeywordTrendWeekly> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO keyword_trend_weekly (
                `start_date_of_week`,
                `end_date_of_week`,
                `keyword`,
                `total_clicks`,
                `total_sales`,
                `total_conversion`,
                `asin_1`,
                `asin_1_clicks`,
                `asin_1_sales`,
                `asin_1_conversion`,
                `asin_2`,
                `asin_2_clicks`,
                `asin_2_sales`,
                `asin_2_conversion`,
                `asin_3`,
                `asin_3_clicks`,
                `asin_3_sales`,
                `asin_3_conversion`,
                `asin`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', '{2}', {3}, {4}, {5}, '{6}', {7}, {8}, {9}, '{10}', {11}, {12}, {13}, '{14}', {15}, {16}, {17}, '{18}')",
                    item.start_date_of_week,
                    item.end_date_of_week,
                    Regex.Replace(item.keyword.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.total_clicks.ToString(),
                    item.total_sales.ToString(),
                    item.total_conversion.ToString(),
                    item.asin_1,
                    item.asin_1_clicks.ToString(),
                    item.asin_1_sales.ToString(),
                    item.asin_1_conversion.ToString(),
                    item.asin_2,
                    item.asin_2_clicks.ToString(),
                    item.asin_2_sales.ToString(),
                    item.asin_2_conversion.ToString(),
                    item.asin_3,
                    item.asin_3_clicks.ToString(),
                    item.asin_3_sales.ToString(),
                    item.asin_3_conversion.ToString(),
                    item.asin
                ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `start_date_of_week`=VALUES(`start_date_of_week`),
                    `end_date_of_week`=VALUES(`end_date_of_week`),
                    `keyword`=VALUES(`keyword`),
                    `total_clicks`=VALUES(`total_clicks`),
                    `total_sales`=VALUES(`total_sales`),
                    `total_conversion`=VALUES(`total_conversion`),
                    `asin_1`=VALUES(`asin_1`),
                    `asin_1_clicks`=VALUES(`asin_1_clicks`),
                    `asin_1_sales`=VALUES(`asin_1_sales`),
                    `asin_1_conversion`=VALUES(`asin_1_conversion`),
                    `asin_2`=VALUES(`asin_2`),
                    `asin_2_clicks`=VALUES(`asin_2_clicks`),
                    `asin_2_sales`=VALUES(`asin_2_sales`),
                    `asin_2_conversion`=VALUES(`asin_2_conversion`),
                    `asin_3`=VALUES(`asin_3`),
                    `asin_3_clicks`=VALUES(`asin_3_clicks`),
                    `asin_3_sales`=VALUES(`asin_3_sales`),
                    `asin_3_conversion`=VALUES(`asin_3_conversion`),
                    `asin`=VALUES(`asin`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
