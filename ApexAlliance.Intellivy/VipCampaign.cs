using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Intellivy
{
    public class VipCampaign
    {
        public long? in_id { get; set; }
        public string product_asin { get; set; }
        public string name { get; set; }
        public bool can_copy { get; set; }
        public string campaign_end { get; set; }
        public string campaign_start { get; set; }
        public string campaign_type { get; set; }
        public decimal? costs { get; set; }
        public string currency_code { get; set; }
        public int? duration { get; set; }
        public string keywords { get; set; }
        public string keywords_secondary { get; set; }
        public string keywords_fluff { get; set; }
        public string lifecycle { get; set; }
        public string marketplace_id { get; set; }
        public int? total { get; set; }
        public int? progress { get; set; }
        public string copy_url { get; set; }
        public string edit_url { get; set; }
        public string pause_url { get; set; }
        public string invoice_url { get; set; }
        public int? store_id { get; set; }
        public DateTime added_date { get; set; }

        public ReferenceDb Db { get; set; }

        public VipCampaign() { }

        public VipCampaign(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<VipCampaign> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `in_vip_campaigns` (
                `in_id`,
                `product_asin`,
                `name`,
                `can_copy`,
                `campaign_end`,
                `campaign_start`,
                `campaign_type`,
                `costs`,
                `currency_code`,
                `duration`,
                `keywords`,
                `keywords_secondary`,
                `keywords_fluff`,
                `lifecycle`,
                `marketplace_id`,
                `total`,
                `progress`,
                `copy_url`,
                `edit_url`,
                `pause_url`,
                `invoice_url`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21})",
                    item.in_id.HasValue ? item.in_id.ToString() : "NULL",
                    item.product_asin != null && !string.IsNullOrEmpty(item.product_asin) ? string.Format("'{0}'", item.product_asin) : "NULL",
                    item.name != null && !string.IsNullOrEmpty(item.name) ? string.Format("'{0}'", item.name) : "NULL",
                    item.can_copy ? 1 : 0,
                    item.campaign_end != null && !string.IsNullOrEmpty(item.campaign_end) ? string.Format("'{0}'", item.campaign_end) : "NULL",
                    item.campaign_start != null && !string.IsNullOrEmpty(item.campaign_start) ? string.Format("'{0}'", item.campaign_start) : "NULL",
                    item.campaign_type != null && !string.IsNullOrEmpty(item.campaign_type) ? string.Format("'{0}'", item.campaign_type) : "NULL",
                    item.costs.HasValue ? item.costs.ToString() : "NULL",
                    item.currency_code != null && !string.IsNullOrEmpty(item.currency_code) ? string.Format("'{0}'", item.currency_code) : "NULL",
                    item.duration.HasValue ? item.duration.ToString() : "NULL",
                    item.keywords != null && !string.IsNullOrEmpty(item.keywords) ? string.Format("'{0}'", item.keywords) : "NULL",
                    item.keywords_secondary != null && !string.IsNullOrEmpty(item.keywords_secondary) ? string.Format("'{0}'", item.keywords_secondary) : "NULL",
                    item.keywords_fluff != null && !string.IsNullOrEmpty(item.keywords_fluff) ? string.Format("'{0}'", item.keywords_fluff) : "NULL",
                    item.lifecycle != null && !string.IsNullOrEmpty(item.lifecycle) ? string.Format("'{0}'", item.lifecycle) : "NULL",
                    item.marketplace_id != null && !string.IsNullOrEmpty(item.marketplace_id) ? string.Format("'{0}'", item.marketplace_id) : "NULL",
                    item.total.HasValue ? item.total.ToString() : "NULL",
                    item.progress.HasValue ? item.progress.ToString() : "NULL",
                    item.copy_url != null && !string.IsNullOrEmpty(item.copy_url) ? string.Format("'{0}'", item.copy_url) : "NULL",
                    item.edit_url != null && !string.IsNullOrEmpty(item.edit_url) ? string.Format("'{0}'", item.edit_url) : "NULL",
                    item.pause_url != null && !string.IsNullOrEmpty(item.pause_url) ? string.Format("'{0}'", item.pause_url) : "NULL",
                    item.invoice_url != null && !string.IsNullOrEmpty(item.invoice_url) ? string.Format("'{0}'", item.invoice_url) : "NULL",
                    item.store_id.HasValue ? item.store_id.ToString() : "NULL"));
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
            sCommand.Append("DELETE FROM `in_vip_campaigns`");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
