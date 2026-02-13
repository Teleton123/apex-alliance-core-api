using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace ApexAlliance.BrandAnalytics
{
    public class BaWeeklyDataQuery
    {
        public ReferenceDb Db { get; }

        public BaWeeklyDataQuery(ReferenceDb db)
        {
            Db = db;
        }

        public async Task<List<BaWeeklyData>> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `ba_weekly_asin_search_query_data`";
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return result;
        }

        private async Task<List<BaWeeklyData>> ReadAllAsync(DbDataReader reader)
        {
            var data = new List<BaWeeklyData>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var item = new BaWeeklyData(Db)
                    {
                        asin = reader.GetString(0),
                        end_date_of_week = reader.GetDateTime(1),
                        week_number = reader.GetString(2),
                        year = reader.GetString(3),
                        query = reader.GetString(4),
                        query_rank = reader.GetInt32(5),
                        query_volume = reader.GetInt32(6),
                        impressions = reader.GetInt32(7),
                        count_impressions = reader.GetInt32(8),
                        share_impressions_percentage = reader.GetFloat(9),
                        clicks = reader.GetInt32(10),
                        click_rate_percentage = reader.GetFloat(11),
                        count_clicks = reader.GetInt32(12),
                        share_clicks_percentage = reader.GetFloat(13),
                        cart_adds = reader.GetInt32(14),
                        cart_add_rate_percentage = reader.GetFloat(15),
                        count_cart_adds = reader.GetInt32(16),
                        share_cart_adds_percentage = reader.GetFloat(17),
                        purchases = reader.GetInt32(18),
                        purchase_rate_percentage = reader.GetFloat(19),
                        count_purchases = reader.GetInt32(20),
                        share_purchases_percentage = reader.GetFloat(21),
                        date_added = reader.GetDateTime(22)
                    };

                    data.Add(item);
                }
            }
            return data;
        }
    }
}
