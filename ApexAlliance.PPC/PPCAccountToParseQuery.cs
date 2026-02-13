using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace ApexAlliance.PPC
{
    public class PPCAccountToParseQuery
    {
        public BizrepDb Db { get; }

        public PPCAccountToParseQuery(BizrepDb db)
        {
            Db = db;
        }

        public async Task<List<PPCAccountToParse>> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `ppc_accounts_to_parse`";
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return result;
        }

        private async Task<List<PPCAccountToParse>> ReadAllAsync(DbDataReader reader)
        {
            var accounts = new List<PPCAccountToParse>();
            using (reader)
            {
                while(await reader.ReadAsync())
                {
                    var account = new PPCAccountToParse(Db)
                    {
                        id = reader.GetInt32(0),
                        name = reader.GetString(1),
                        parse_sponsoredProducts_advertisedProduct = reader.GetBoolean(2),
                        parse_sponsoredBrands_campaign = reader.GetBoolean(3),
                        parse_sponsoredBrandsVideo_campaign = reader.GetBoolean(4),
                        parse_sponsoredDisplay_campaign = reader.GetBoolean(5),
                        entity_id = reader.GetString(6)
                    };
                    accounts.Add(account);
                }
            }
            return accounts;
        }
    }
}
