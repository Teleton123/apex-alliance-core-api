using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class ChangeLog
    {
        public int id { get; set; }
        public string date { get; set; }
        public string asin { get; set; }
        public string campaign { get; set; }
        public string ad_group { get; set; }
        public string keyword { get; set; }
        public string action { get; set; }
        public string rule { get; set; }
        public string criteria { get; set; }
        public string change { get; set; }
        public string code { get; set; }
        public string details { get; set; }
        public string user { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public ChangeLog() { }

        public ChangeLog(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<ChangeLog> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `changelog` (
                `date`,
                `asin`,
                `campaign`,
                `ad_group`,
                `keyword`,
                `action`,
                `rule`,
                `criteria`,
                `change`,
                `code`,
                `details`,
                `user`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, '{11}', {12})",
                    item.date,
                    !string.IsNullOrEmpty(item.asin) ? "'" + item.asin + "'" : "NULL",
                    !string.IsNullOrEmpty(item.campaign) ? "'" + Regex.Replace(item.campaign.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.ad_group) ? "'" + Regex.Replace(item.ad_group.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.keyword) ? "'" + Regex.Replace(item.keyword.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.action) ? "'" + Regex.Replace(item.action.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.rule) ? "'" + Regex.Replace(item.rule.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.criteria) ? "'" + Regex.Replace(item.criteria.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.change) ? "'" + Regex.Replace(item.change.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.code) ? "'" + Regex.Replace(item.code.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    !string.IsNullOrEmpty(item.details) ? "'" + Regex.Replace(item.details.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") + "'" : "NULL",
                    item.user,
                    item.store_id!= null ? item.store_id.ToString() : "NULL"));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
