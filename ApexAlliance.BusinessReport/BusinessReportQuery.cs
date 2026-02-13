using ApexAlliance.DBs;
using MySqlConnector;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.BusinessReport
{
    public class BusinessReportQuery
    {
        public BizrepDb Db { get; }

        public BusinessReportQuery(BizrepDb db)
        {
            Db = db;
        }

        public async Task<string?> GetLastInsertedReportDateByUserId(int userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `AsinReports_4` WHERE `user_id` = @userId ORDER BY `time` DESC LIMIT 1";
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@userId",
                DbType = DbType.Int32,
                Value = userId,
            });
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            if(result.Count() > 0)
            {
                return result.First().time.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                return null;
            }
        }

        private async Task<List<BusinessReport>> ReadAllAsync(DbDataReader reader)
        {
            var reports = new List<BusinessReport>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var review = new BusinessReport(Db)
                    {
                        id = reader.GetInt32(0),
                        parent_asin = reader.GetString(1),
                        child_asin = reader.GetString(2),
                        title = reader.GetString(3),
                        sessions = reader.GetInt32(4),
                        session_percentage = reader.GetDecimal(5),
                        page_views = reader.GetInt32(6),
                        page_views_percentage = reader.GetDecimal(7),
                        buy_box_percentage = reader.GetDecimal(8),
                        units_ordered = reader.GetInt32(9),
                        units_ordered_b2b = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10),
                        unit_session_percentage = reader.GetDecimal(11),
                        unit_session_percentage_b2b = reader.IsDBNull(12) ? (decimal?)null : reader.GetDecimal(12),
                        ordered_product_sales = reader.GetDecimal(13),
                        ordered_product_sales_b2b = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14),
                        total_order_items = reader.GetInt32(15),
                        total_order_items_b2b = reader.IsDBNull(16) ? (int?)null : reader.GetInt32(16),
                        user_id = reader.GetInt32(17),
                        added_date = reader.GetDateTime(18),
                        time = reader.GetDateTime(19)
                    };
                    reports.Add(review);
                }
            }
            return reports;
        }
    }
}
