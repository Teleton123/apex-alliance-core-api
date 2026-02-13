using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class Placement
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string date { get; set; }
        public string campaign_id { get; set; }
        public string campaign_name { get; set; }
        public string state { get; set; }
        public string type { get; set; }
        public int? placement_type { get; set; }
        public string placement { get; set; }
        public int? impressions { get; set; }
        public int? clicks { get; set; }
        public decimal? sales { get; set; }
        public decimal? spent { get; set; }
        public int? orders { get; set; }
        public int? units { get; set; }
        public decimal? acos { get; set; }
        public decimal? conversion { get; set; }
        public decimal? cost_per_click { get; set; }
        public decimal? click_through_rate { get; set; }
        public decimal? roas { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public Placement() { }

        public Placement(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Placement> data)
        {
            using var cmd = Db.Connection.CreateCommand();
            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");

            sCommand.Append(@"INSERT INTO `placements` (
                `asin`,
                `date`,
                `campaign_id`,
                `campaign_name`,
                `state`,
                `type`,
                `placement_type`,
                `placement`,
                `impressions`,
                `clicks`,
                `sales`,
                `spent`,
                `orders`,
                `units`,
                `acos`,
                `conversion`,
                `cost_per_click`,
                `click_through_rate`,
                `roas`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19})",
                    item.asin,
                    item.date,
                    item.campaign_id != null ? "'" + item.campaign_id.ToString() + "'" : "NULL",
                    item.campaign_name != null ? "'" + item.campaign_name + "'" : "NULL",
                    item.state != null ? "'" + item.state + "'" : "NULL",
                    item.type != null ? "'" + item.type + "'" : "NULL",
                    item.placement_type != null ? item.placement_type.ToString() : "NULL",
                    item.placement != null ? "'" + item.placement + "'" : "NULL",
                    item.impressions != null ? item.impressions.ToString() : "NULL",
                    item.clicks != null ? item.clicks.ToString() : "NULL",
                    item.sales != null ? item.sales.ToString() : "NULL",
                    item.spent != null ? item.spent.ToString() : "NULL",
                    item.orders != null ? item.orders.ToString() : "NULL",
                    item.units != null ? item.units.ToString() : "NULL",
                    item.acos != null ? item.acos.ToString() : "NULL",
                    item.conversion != null ? item.conversion.ToString() : "NULL",
                    item.cost_per_click != null ? item.cost_per_click.ToString() : "NULL",
                    item.click_through_rate != null ? item.click_through_rate.ToString() : "NULL",
                    item.roas != null ? item.roas.ToString() : "NULL",
                    item.store_id != null ? item.store_id.ToString() : "NULL"));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public void DeleteDataForLastSevenDays(string asin, int storeId)
        {
            var date = DateTime.Now.AddDays(-1);
            var datesToDeleteData = new List<string>();
            while (datesToDeleteData.Count() <= 7)
            {
                var dateString = "'" + date.ToString("yyyy-MM-dd") + "'";
                datesToDeleteData.Add(dateString);
                date = date.AddDays(-1);
            }

            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append("DELETE FROM `placements` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " AND `date` IN (");
            sCommand.Append(string.Join(", ", datesToDeleteData));
            sCommand.Append(")");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
