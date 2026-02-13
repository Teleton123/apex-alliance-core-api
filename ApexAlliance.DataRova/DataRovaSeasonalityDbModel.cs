using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.DataRova
{
    public class DataRovaSeasonalityDbModel
    {
        public int id { get; set; }
        public int project_id { get; set; }
        public int? week { get; set; }
        public string date0YearAgo { get; set; }
        public string date1YearAgo { get; set; }
        public string date2YearAgo { get; set; }
        public string date3YearAgo { get; set; }
        public string date4YearAgo { get; set; }
        public string marketplace { get; set; }
        public int? sales0 { get; set; }
        public int? sales1 { get; set; }
        public int? sales2 { get; set; }
        public int? sales3 { get; set; }
        public int? sales4 { get; set; }
        public int? clicks0 { get; set; }
        public int? clicks1 { get; set; }
        public int? clicks2 { get; set; }
        public int? clicks3 { get; set; }
        public int? clicks4 { get; set; }
        public decimal? conv_rate0 { get; set; }
        public decimal? conv_rate1 { get; set; }
        public decimal? conv_rate2 { get; set; }
        public decimal? conv_rate3 { get; set; }
        public decimal? conv_rate4 { get; set; }

        public DataRovaDb Db { get; set; }

        public DataRovaSeasonalityDbModel() { }

        public DataRovaSeasonalityDbModel(DataRovaDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<DataRovaSeasonalityDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO seasonality (
                `project_id`,
                `week`,
                `date0YearAgo`,
                `date1YearAgo`,
                `date2YearAgo`,
                `date3YearAgo`,
                `date4YearAgo`,
                `marketplace`,
                `sales0`,
                `sales1`,
                `sales2`,
                `sales3`,
                `sales4`,
                `clicks0`,
                `clicks1`,
                `clicks2`,
                `clicks3`,
                `clicks4`,
                `conv_rate0`,
                `conv_rate1`,
                `conv_rate2`,
                `conv_rate3`,
                `conv_rate4`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22})",
                    DataHelpers.GetInt32(item.project_id),
                    DataHelpers.GetInt32(item.week),
                    DataHelpers.GetString(item.date0YearAgo),
                    DataHelpers.GetString(item.date1YearAgo),
                    DataHelpers.GetString(item.date2YearAgo),
                    DataHelpers.GetString(item.date3YearAgo),
                    DataHelpers.GetString(item.date4YearAgo),
                    DataHelpers.GetString(item.marketplace),
                    DataHelpers.GetInt32(item.sales0),
                    DataHelpers.GetInt32(item.sales1),
                    DataHelpers.GetInt32(item.sales2),
                    DataHelpers.GetInt32(item.sales3),
                    DataHelpers.GetInt32(item.sales4),
                    DataHelpers.GetInt32(item.clicks0),
                    DataHelpers.GetInt32(item.clicks1),
                    DataHelpers.GetInt32(item.clicks2),
                    DataHelpers.GetInt32(item.clicks3),
                    DataHelpers.GetInt32(item.clicks4),
                    DataHelpers.GetDecimal(item.conv_rate0),
                    DataHelpers.GetDecimal(item.conv_rate1),
                    DataHelpers.GetDecimal(item.conv_rate2),
                    DataHelpers.GetDecimal(item.conv_rate3),
                    DataHelpers.GetDecimal(item.conv_rate4)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `project_id`=VALUES(`project_id`),
                    `week`=VALUES(`week`),
                    `date0YearAgo`=VALUES(`date0YearAgo`),
                    `date1YearAgo`=VALUES(`date1YearAgo`),
                    `date2YearAgo`=VALUES(`date2YearAgo`),
                    `date3YearAgo`=VALUES(`date3YearAgo`),
                    `date4YearAgo`=VALUES(`date4YearAgo`),
                    `marketplace`=VALUES(`marketplace`),
                    `sales0`=VALUES(`sales0`),
                    `sales1`=VALUES(`sales1`),
                    `sales2`=VALUES(`sales2`),
                    `sales3`=VALUES(`sales3`),
                    `sales4`=VALUES(`sales4`),
                    `clicks0`=VALUES(`clicks0`),
                    `clicks1`=VALUES(`clicks1`),
                    `clicks2`=VALUES(`clicks2`),
                    `clicks3`=VALUES(`clicks3`),
                    `clicks4`=VALUES(`clicks4`),
                    `conv_rate0`=VALUES(`conv_rate0`),
                    `conv_rate1`=VALUES(`conv_rate1`),
                    `conv_rate2`=VALUES(`conv_rate2`),
                    `conv_rate3`=VALUES(`conv_rate3`),
                    `conv_rate4`=VALUES(`conv_rate4`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
