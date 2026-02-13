using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.EcomAnalytics
{
    public class KeywordTrend
    {
        public int id { get; set; }
        public string date { get; set; }
        public string keyword { get; set; }
        public int clicks { get; set; }
        public int sales { get; set; }
        public DateTime added_on { get; set; }
        public string asin { get; set; }

        public EcomAnalyticsDb Db { get; set; }

        public KeywordTrend() { }

        public KeywordTrend(EcomAnalyticsDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<KeywordTrend> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO keyword_trend (
                `date`,
                `keyword`,
                `clicks`,
                `sales`,
                `asin`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', {2}, {3}, '{4}')",
                    item.date,
                    Regex.Replace(item.keyword.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.clicks.ToString(),
                    item.sales.ToString(),
                    item.asin
                ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `date`=VALUES(`date`),
                    `keyword`=VALUES(`keyword`),
                    `clicks`=VALUES(`clicks`),
                    `sales`=VALUES(`sales`),
                    `asin`=VALUES(`asin`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
