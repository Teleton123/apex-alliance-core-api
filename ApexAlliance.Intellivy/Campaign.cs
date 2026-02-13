using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Intellivy
{
    public class Campaign
    {
        public string unique_id { get; set; }
        public int? store_id { get; set; }
        public int? data_id { get; set; }
        public string data_name { get; set; }
        public int? data_type { get; set; }
        public string data_type_name { get; set; }
        public string data_keywords { get; set; }
        public string data_custom_link { get; set; }
        public string data_custom_review_page { get; set; }
        public DateTime? data_start_date { get; set; }
        public DateTime? data_end_date { get; set; }
        public int? data_duration { get; set; }
        public int? data_total { get; set; }
        public string data_currency_code { get; set; }
        public decimal? data_price { get; set; }
        public decimal? data_total_cashback_payed { get; set; }
        public decimal? data_final_total { get; set; }
        public string data_lifecycle { get; set; }
        public int? data_product_test_id { get; set; }
        public string data_product_test_marketplace { get; set; }
        public string data_product_test_country { get; set; }
        public string data_product_test_product_asin { get; set; }
        public string data_product_test_product_title { get; set; }
        public string data_product_test_link { get; set; }
        public string data_url_rotator_id { get; set; }
        public string data_url_rotator { get; set; }
        public string data_url_rotator_review { get; set; }
        public string data_invoice_url { get; set; }
        public int? data_questionnaires_count { get; set; }
        public int? data_claim_count { get; set; }

        public ReferenceDb Db { get; set; }

        public Campaign() { }

        public Campaign(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Campaign> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `in_campaigns` (
                `unique_id`,
                `store_id`,
                `data_id`,
                `data_name`,
                `data_type`,
                `data_type_name`,
                `data_keywords`,
                `data_custom_link`,
                `data_custom_review_page`,
                `data_start_date`,
                `data_end_date`,
                `data_duration`,
                `data_total`,
                `data_currency_code`,
                `data_price`,
                `data_total_cashback_payed`,
                `data_final_total`,
                `data_lifecycle`,
                `data_product_test_id`,
                `data_product_test_marketplace`,
                `data_product_test_country`,
                `data_product_test_product_asin`,
                `data_product_test_product_title`,
                `data_product_test_link`,
                `data_url_rotator_id`,
                `data_url_rotator`,
                `data_url_rotator_review`,
                `data_invoice_url`,
                `data_questionnaires_count`,
                `data_claim_count`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25}, {26}, {27}, {28}, {29})",
                    item.unique_id != null && !string.IsNullOrEmpty(item.unique_id) ? string.Format("'{0}'", item.unique_id) : "NULL",
                    item.store_id.HasValue ? item.store_id.ToString() : "NULL",
                    item.data_id.HasValue ? item.data_id.ToString() : "NULL",
                    item.data_name != null && !string.IsNullOrEmpty(item.data_name) ? string.Format("'{0}'", item.data_name) : "NULL",
                    item.data_type.HasValue ? item.data_type.ToString() : "NULL",
                    item.data_type_name != null && !string.IsNullOrEmpty(item.data_type_name) ? string.Format("'{0}'", item.data_type_name) : "NULL",
                    item.data_keywords != null && !string.IsNullOrEmpty(item.data_keywords) ? string.Format("'{0}'", item.data_keywords) : "NULL",
                    item.data_custom_link != null && !string.IsNullOrEmpty(item.data_custom_link) ? string.Format("'{0}'", item.data_custom_link) : "NULL",
                    item.data_custom_review_page != null && !string.IsNullOrEmpty(item.data_custom_review_page) ? string.Format("'{0}'", item.data_custom_review_page) : "NULL",
                    item.data_start_date != null ? string.Format("'{0}'", item.data_start_date.Value.ToString("yyyy-MM-hh")) : "NULL",
                    item.data_end_date != null ? string.Format("'{0}'", item.data_end_date.Value.ToString("yyyy-MM-hh")) : "NULL",
                    item.data_duration.HasValue ? item.data_duration.ToString() : "NULL",
                    item.data_total.HasValue ? item.data_total.ToString() : "NULL",
                    item.data_currency_code != null && !string.IsNullOrEmpty(item.data_currency_code) ? string.Format("'{0}'", item.data_currency_code) : "NULL",
                    item.data_price.HasValue ? item.data_price.ToString() : "NULL",
                    item.data_total_cashback_payed.HasValue ? item.data_total_cashback_payed.ToString() : "NULL",
                    item.data_final_total.HasValue ? item.data_final_total.ToString() : "NULL",
                    item.data_lifecycle != null && !string.IsNullOrEmpty(item.data_lifecycle) ? string.Format("'{0}'", item.data_lifecycle) : "NULL",
                    item.data_product_test_id.HasValue ? item.data_product_test_id.ToString() : "NULL",
                    item.data_product_test_marketplace != null && !string.IsNullOrEmpty(item.data_product_test_marketplace) ? string.Format("'{0}'", item.data_product_test_marketplace) : "NULL",
                    item.data_product_test_country != null && !string.IsNullOrEmpty(item.data_product_test_country) ? string.Format("'{0}'", item.data_product_test_country) : "NULL",
                    item.data_product_test_product_asin != null && !string.IsNullOrEmpty(item.data_product_test_product_asin) ? string.Format("'{0}'", item.data_product_test_product_asin) : "NULL",
                    item.data_product_test_product_title != null && !string.IsNullOrEmpty(item.data_product_test_product_title) ? string.Format("'{0}'", item.data_product_test_product_title) : "NULL",
                    item.data_product_test_link != null && !string.IsNullOrEmpty(item.data_product_test_link) ? string.Format("'{0}'", item.data_product_test_link) : "NULL",
                    item.data_url_rotator_id != null && !string.IsNullOrEmpty(item.data_url_rotator_id) ? string.Format("'{0}'", item.data_url_rotator_id) : "NULL",
                    item.data_url_rotator != null && !string.IsNullOrEmpty(item.data_url_rotator) ? string.Format("'{0}'", item.data_url_rotator) : "NULL",
                    item.data_url_rotator_review != null && !string.IsNullOrEmpty(item.data_url_rotator_review) ? string.Format("'{0}'", item.data_url_rotator_review) : "NULL",
                    item.data_invoice_url != null && !string.IsNullOrEmpty(item.data_invoice_url) ? string.Format("'{0}'", item.data_invoice_url) : "NULL",
                    item.data_questionnaires_count.HasValue ? item.data_questionnaires_count.ToString() : "NULL",
                    item.data_claim_count.HasValue ? item.data_claim_count.ToString() : "NULL"));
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
            sCommand.Append("DELETE FROM `in_campaigns`");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
