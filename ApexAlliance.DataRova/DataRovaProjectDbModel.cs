using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.DataRova
{
    public class DataRovaProjectDbModel
    {
        public int project_id { get; set; }
        public string name { get; set; }
        public string primary_asin { get; set; }
        public string updated_at { get; set; }

        public DataRovaDb Db { get; set; }

        public DataRovaProjectDbModel() { }

        public DataRovaProjectDbModel(DataRovaDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<DataRovaProjectDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO projects (
                `project_id`,
                `name`,
                `primary_asin`,
                `updated_at`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3})",
                    DataHelpers.GetInt32(item.project_id),
                    DataHelpers.GetString(item.name),
                    DataHelpers.GetString(item.primary_asin),
                    DataHelpers.GetString(item.updated_at)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `project_id`=VALUES(`project_id`),
                    `name`=VALUES(`name`),
                    `primary_asin`=VALUES(`primary_asin`),
                    `updated_at`=VALUES(`updated_at`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
