using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.HeliumTen
{
    public class AmazonChoiceKeyword
    {
        public int id { get; set; }
        public string keyword_phrase { get; set; }
        public int? search_volume { get; set; }
        public int? title_density { get; set; }
        public int? organic_rank { get; set; }
        public DateTime date_added { get; set; }
        public string asin { get; set; }

        public HeliumTenDb Db { get; set; }

        public AmazonChoiceKeyword() { }

        public AmazonChoiceKeyword(HeliumTenDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<AmazonChoiceKeyword> data)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO kw_acb (keyword_phrase, search_volume, title_density, organic_rank, asin) VALUES ");
            List<string> Rows = new List<string>();
            data.ForEach((item) => {
                Rows.Add(string.Format("('{0}', {1}, {2}, {3}, '{4}')",
                    Regex.Replace(item.keyword_phrase.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.search_volume.HasValue ? item.search_volume.Value.ToString() : "NULL",
                    item.title_density.HasValue ? item.title_density.Value.ToString() : "NULL",
                    item.organic_rank.HasValue ? item.organic_rank.Value.ToString() : "NULL",
                    item.asin));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
