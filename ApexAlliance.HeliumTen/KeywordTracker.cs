using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.HeliumTen
{
    public class KeywordTracker
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string keyword { get; set; }
        public string market { get; set; }
        public int? mo_volume { get; set; }
        public int? organic_rank { get; set; }
        public int? sponsored_position { get; set; }
        public string date_added { get; set; }
        public int? keyword_sales { get; set; }

        public HeliumTenDb Db { get; set; }

        public KeywordTracker()
        {

        }

        public KeywordTracker(HeliumTenDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<KeywordTracker> data)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO kw_tracker (asin, keyword, market, mo_volume, organic_rank, sponsored_position, date_added, keyword_sales) VALUES ");
            List<string> Rows = new List<string>();
            data.ForEach((item) => {
                Rows.Add(string.Format("('{0}', '{1}', '{2}', {3}, {4}, {5}, '{6}', {7})",
                    item.asin,
                    Regex.Replace(item.keyword.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.market,
                    item.mo_volume.HasValue ? item.mo_volume.Value.ToString() : "NULL",
                    item.organic_rank.HasValue ? item.organic_rank.Value.ToString() : "NULL",
                    item.sponsored_position.HasValue ? item.sponsored_position.Value.ToString() : "NULL",
                    item.date_added,
                    item.keyword_sales.HasValue ? item.keyword_sales.Value.ToString() : "NULL"));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
