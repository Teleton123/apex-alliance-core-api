using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.DataRova
{
    public class DataRovaRankDbModel
    {
        public int id { get; set; }
        public int project_id { get; set; }
        public string date { get; set; }
        public string keyword { get; set; }
        public string asin { get; set; }
        public long? agg_organic_rank { get; set; }
        public long? agg_sponsored_rank { get; set; }
        public bool? agg_choice_badge { get; set; }
        public string rankedAsin { get; set; }
        public int? salesvolume { get; set; }

        public DataRovaDb Db { get; set; }

        public DataRovaRankDbModel() { }

        public DataRovaRankDbModel(DataRovaDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<DataRovaRankDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO ranks (
                `project_id`,
                `date`,
                `keyword`,
                `asin`,
                `agg_organic_rank`,
                `agg_sponsored_rank`,
                `agg_choice_badge`,
                `rankedAsin`,
                `salesvolume`
            ) VALUES ");

            data.ForEach((item) =>
            {
                string keyword = item.keyword;
                if (!string.IsNullOrEmpty(keyword) && keyword.EndsWith(@"\"))
                {
                    keyword = keyword.Replace(@"\", @"\\");
                }
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8})",
                    DataHelpers.GetInt32(item.project_id),
                    DataHelpers.GetString(item.date),
                    DataHelpers.GetString(keyword),
                    DataHelpers.GetString(item.asin),
                    DataHelpers.GetInt64(item.agg_organic_rank),
                    DataHelpers.GetInt64(item.agg_sponsored_rank),
                    DataHelpers.GetBool(item.agg_choice_badge),
                    DataHelpers.GetString(item.rankedAsin),
                    DataHelpers.GetInt32(item.salesvolume)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `project_id`=VALUES(`project_id`),
                    `date`=VALUES(`date`),
                    `keyword`=VALUES(`keyword`),
                    `asin`=VALUES(`asin`),
                    `agg_organic_rank`=VALUES(`agg_organic_rank`),
                    `agg_sponsored_rank`=VALUES(`agg_sponsored_rank`),
                    `agg_choice_badge`=VALUES(`agg_choice_badge`),
                    `rankedAsin`=VALUES(`rankedAsin`),
                    `salesvolume`=VALUES(`salesvolume`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
