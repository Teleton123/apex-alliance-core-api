using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Keepa
{
    public class KeepaProductVariationDbModel
    {
        public string ref_id { get; set; }
        public string asin { get; set; }
        public string dimension { get; set; }
        public string value { get; set; }

        public ReferenceDb Db { get; set; }

        public KeepaProductVariationDbModel() { }

        public KeepaProductVariationDbModel(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<KeepaProductVariationDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `new_t_PL_keepa_variations` (
                `ref_id`,
                `asin`,
                `dimension`,
                `value`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3})",
                    DataHelpers.GetString(item.ref_id),
                    DataHelpers.GetString(item.asin),
                    DataHelpers.GetString(item.dimension),
                    DataHelpers.GetString(item.value)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
