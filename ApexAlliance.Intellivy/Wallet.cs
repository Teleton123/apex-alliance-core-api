using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.Intellivy
{
    public class Wallet
    {
        public int in_id { get; set; }
        public int? store_id { get; set; }
        public decimal? balance { get; set; }
        public string created_at { get; set; }
        public string currency_code { get; set; }
        public string description { get; set; }
        public int? model_id { get; set; }
        public string model_type { get; set; }
        public decimal? mutation { get; set; }
        public string remarks { get; set; }
        public int? invoice_id { get; set; }
        public int? invoice_subject_id { get; set; }
        public string invoice_subject_type { get; set; }
        public string invoice_title { get; set; }
        public string invoice_url { get; set; }
        public int? model_invoice_id { get; set; }
        public int? model_invoice_subject_id { get; set; }
        public string model_invoice_subject_type { get; set; }
        public string model_invoice_title { get; set; }
        public string model_invoice_url { get; set; }
        public DateTime added_date { get; set; }

        public ReferenceDb Db { get; set; }

        public Wallet() { }

        public Wallet(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<Wallet> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `in_wallet` (
                `in_id`,
                `store_id`,
                `balance`,
                `created_at`,
                `currency_code`,
                `description`,
                `model_id`,
                `model_type`,
                `mutation`,
                `remarks`,
                `invoice_id`,
                `invoice_subject_id`,
                `invoice_subject_type`,
                `invoice_title`,
                `invoice_url`,
                `model_invoice_id`,
                `model_invoice_subject_id`,
                `model_invoice_subject_type`,
                `model_invoice_title`,
                `model_invoice_url`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19})",
                    item.in_id,
                    item.store_id.HasValue ? item.store_id.ToString() : "NULL",
                    item.balance.HasValue ? item.balance.ToString() : "NULL",
                    item.created_at != null && !string.IsNullOrEmpty(item.created_at) ? string.Format("'{0}'", item.created_at) : "NULL",
                    item.currency_code != null && !string.IsNullOrEmpty(item.currency_code) ? string.Format("'{0}'", item.currency_code) : "NULL",
                    item.description != null && !string.IsNullOrEmpty(item.description) ? string.Format("'{0}'", Regex.Replace(item.description.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "")) : "NULL",
                    item.model_id.HasValue ? item.model_id.ToString() : "NULL",
                    item.model_type != null && !string.IsNullOrEmpty(item.model_type) ? string.Format("'{0}'", item.model_type) : "NULL",
                    item.mutation.HasValue ? item.mutation.ToString() : "NULL",
                    item.remarks != null && !string.IsNullOrEmpty(item.remarks) ? string.Format("'{0}'", item.remarks) : "NULL",
                    item.invoice_id.HasValue ? item.invoice_id.ToString() : "NULL",
                    item.invoice_subject_id.HasValue ? item.invoice_subject_id.ToString() : "NULL",
                    item.invoice_subject_type != null && !string.IsNullOrEmpty(item.invoice_subject_type) ? string.Format("'{0}'", item.invoice_subject_type) : "NULL",
                    item.invoice_title != null && !string.IsNullOrEmpty(item.invoice_title) ? string.Format("'{0}'", item.invoice_title) : "NULL",
                    item.invoice_url != null && !string.IsNullOrEmpty(item.invoice_url) ? string.Format("'{0}'", item.invoice_url) : "NULL",
                    item.model_invoice_id.HasValue ? item.model_invoice_id.ToString() : "NULL",
                    item.model_invoice_subject_id.HasValue ? item.model_invoice_subject_id.ToString() : "NULL",
                    item.model_invoice_subject_type != null && !string.IsNullOrEmpty(item.model_invoice_subject_type) ? string.Format("'{0}'", item.model_invoice_subject_type) : "NULL",
                    item.model_invoice_title != null && !string.IsNullOrEmpty(item.model_invoice_title) ? string.Format("'{0}'", item.model_invoice_title) : "NULL",
                    item.model_invoice_url != null && !string.IsNullOrEmpty(item.model_invoice_url) ? string.Format("'{0}'", item.model_invoice_url) : "NULL"));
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
            sCommand.Append("DELETE FROM `in_wallet`");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
