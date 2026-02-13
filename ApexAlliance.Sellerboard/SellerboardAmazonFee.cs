using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.Sellerboard
{
    public class SellerboardAmazonFee
    {
        public int id { get; set; }
        public string ref_id { get; set; }
        public string date { get; set; }
        public string asin { get; set; }
        public int user_id { get; set; }
        public string hint_name { get; set; }
        public string hint { get; set; }
        public string name { get; set; }
        public decimal? amount { get; set; }
        public DateTime added_on { get; set; }

        public SellerboardDb Db { get; set; }

        public SellerboardAmazonFee() { }

        public SellerboardAmazonFee(SellerboardDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<SellerboardAmazonFee> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO sb_data_amazon_fees (
                `ref_id`,
                `date`,
                `asin`,
                `user_id`,
                `hint_name`,
                `hint`,
                `name`,
                `amount`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', '{2}', {3}, '{4}', '{5}', '{6}', {7})",
                    item.ref_id,
                    item.date,
                    item.asin,
                    item.user_id.ToString(),
                    Regex.Replace(item.hint_name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    Regex.Replace(item.hint.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    Regex.Replace(item.name.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    item.amount != null ? item.amount.ToString() : "NULL"
                ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `ref_id`=VALUES(`ref_id`),
                    `date`=VALUES(`date`),
                    `asin`=VALUES(`asin`),
                    `user_id`=VALUES(`user_id`),
                    `hint_name`=VALUES(`hint_name`),
                    `hint`=VALUES(`hint`),
                    `name`=VALUES(`name`),
                    `amount`=VALUES(`amount`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
