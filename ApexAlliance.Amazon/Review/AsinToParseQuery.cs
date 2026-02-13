using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Review
{
    public class AsinToParseQuery
    {
        public TccDb Db { get; }

        public AsinToParseQuery(TccDb db)
        {
            Db = db;
        }

        public async Task<List<AsinToParse>> GetAsinsToParse()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT DISTINCT asin, sales_channel from rep_orders_update_list WHERE asin IN (SELECT DISTINCT asin FROM reference.master_product_list WHERE is_active = 'Yes' and user_id <> 20) and sales_channel in ('Amazon.com','Amazon.ca','Amazon.com.mx') AND user_id not in (20,1);";
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return result;
        }

        private async Task<List<AsinToParse>> ReadAllAsync(DbDataReader reader)
        {
            var data = new List<AsinToParse>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var item = new AsinToParse()
                    {
                        asin = reader.GetString(0),
                        sales_channel = reader.GetString(1)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
