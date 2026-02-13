using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Keepa
{
    public class KeepaProductPromotionDbModel
    {
        public string ref_id { get; set; }
        public string type { get; set; }
        public int? amount { get; set; }
        public int? discount_percent { get; set; }

        public ReferenceDb Db { get; set; }

        public KeepaProductPromotionDbModel() { }

        public KeepaProductPromotionDbModel(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<KeepaProductPromotionDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `new_t_PL_keepa_promotions` (
                `ref_id`,
                `type`,
                `amount`,
                `discount_percent`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3})",
                    DataHelpers.GetString(item.ref_id),
                    DataHelpers.GetString(item.type),
                    DataHelpers.GetInt32(item.amount),
                    DataHelpers.GetInt32(item.discount_percent)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
