using ApexAlliance.DBs;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace ApexAlliance.ScaleInsights
{
    public class ChangeLogQuery
    {
        public ScaleInsightsDb Db { get; }

        public ChangeLogQuery(ScaleInsightsDb db)
        {
            Db = db;
        }

        public List<ChangeLog> GetAll()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `changelog`";
            var result = ReadAll(cmd.ExecuteReader());
            return result;
        }

        public string GetLastDateByUser(string user)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM `changelog` WHERE `user`='" + user + "' ORDER BY `date` DESC LIMIT 1";
            var result = ReadAll(cmd.ExecuteReader());
            if (result.Count() > 0)
            {
                return result.First().date;
            }
            else
            {
                return null;
            }
        }

        private List<ChangeLog> ReadAll(DbDataReader reader)
        {
            var data = new List<ChangeLog>();
            using (reader)
            {
                while (reader.Read())
                {
                    var item = new ChangeLog()
                    {
                        id = reader.GetInt32(0),
                        date = reader.GetString(1),
                        asin = reader.IsDBNull(2) ? null : reader.GetString(2),
                        campaign = reader.IsDBNull(3) ? null : reader.GetString(3),
                        ad_group = reader.IsDBNull(4) ? null : reader.GetString(4),
                        keyword = reader.IsDBNull(5) ? null : reader.GetString(5),
                        action = reader.IsDBNull(6) ? null : reader.GetString(6),
                        rule = reader.IsDBNull(7) ? null : reader.GetString(7),
                        criteria = reader.IsDBNull(8) ? null : reader.GetString(8),
                        change = reader.IsDBNull(9) ? null : reader.GetString(9),
                        code = reader.IsDBNull(10) ? null : reader.GetString(10),
                        details = reader.IsDBNull(11) ? null : reader.GetString(11),
                        user = reader.GetString(12),
                        added_date = reader.GetDateTime(13)
                    };
                    data.Add(item);
                }
            }
            return data;
        }
    }
}
