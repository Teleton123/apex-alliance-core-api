using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Profile
{
    public class AmazonProfileQuery
    {
        public TccDb Db { get; }

        public AmazonProfileQuery(TccDb db)
        {
            Db = db;
        }

        public async Task<List<AmazonProfile>> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `amazon_profile` WHERE `mcid` IS NOT NULL;";
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return result;
        }

        private async Task<List<AmazonProfile>> ReadAllAsync(DbDataReader reader)
        {
            var profiles = new List<AmazonProfile>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var profile = new AmazonProfile(Db)
                    {
                        profile_id = reader.GetInt32(0),
                        profile_name = reader.GetString(1),
                        seller_id = reader.GetString(2),
                        auth_token = reader.GetString(3),
                        access_key = reader.GetString(4),
                        secret_key = reader.GetString(5),
                        //store_url = reader.GetString(6)
                        mws_endpoint = reader.GetString(7),
                        is_active = reader.GetBoolean(8),
                        market_placeID = reader.GetString(9),
                        mcid = reader.GetString(10)
                    };
                    profiles.Add(profile);
                }
            }
            return profiles;
        }
    }
}
