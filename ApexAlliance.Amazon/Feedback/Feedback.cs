using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Feedback
{
    public class Feedback
    {
        public int id { get; set; }
        public DateTime? added_on { get; set; }
        public string date { get; set; }
        public int? rating { get; set; }
        public string order_id { get; set; }
        public string comments { get; set; }
        public string response_comments { get; set; }
        public string user_id { get; set; }

        public BizrepDb Db { get; set; }

        public Feedback()
        {
        }

        public Feedback(BizrepDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Feedback> data)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO feedback_2 (added_on, date, rating, order_id, comments, response_comments, user_id) VALUES ");
            List<string> Rows = new List<string>();
            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}', '{5}', '{6}')",
                    item.added_on.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.date,
                    item.rating,
                    item.order_id,
                    Regex.Replace(item.comments.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.response_comments != null ? Regex.Replace(item.response_comments.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : "",
                    item.user_id));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteFeedbackData(string userId)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"DELETE FROM `feedback_2` WHERE `user_id`='" + userId + "'";
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
