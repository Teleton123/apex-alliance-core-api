using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Keepa
{
    public class KeepaProductUpcListDbModel
    {
        public string ref_id { get; set; }
        public string upc { get; set; }

        public ReferenceDb Db { get; set; }

        public KeepaProductUpcListDbModel() { }

        public KeepaProductUpcListDbModel(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<KeepaProductUpcListDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `new_t_PL_keepa_upc_list` (
                `ref_id`,
                `upc`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1})",
                    DataHelpers.GetString(item.ref_id),
                    DataHelpers.GetString(item.upc)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
