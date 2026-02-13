using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Intellivy
{
    public class Order
    {
        public int id { get; set; }
        public string order_id { get; set; }
        public string campaign_id { get; set; }
        public string created_at { get; set; }
        public DateTime added_on { get; set; }

        public ReferenceDb Db { get; set; }

        public Order() { }

        public Order(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Order> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `in_campaign_orders` (
                `order_id`,
                `campaign_id`,
                `created_at`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2})",
                    item.order_id != null && !string.IsNullOrEmpty(item.order_id) ? string.Format("'{0}'", item.order_id) : "NULL",
                    item.campaign_id != null && !string.IsNullOrEmpty(item.campaign_id) ? string.Format("'{0}'", item.campaign_id) : "NULL",
                    item.created_at != null && !string.IsNullOrEmpty(item.created_at) ? string.Format("'{0}'", item.created_at) : "NULL"));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public void DeleteAllData()
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append("DELETE FROM `in_campaign_orders`");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
