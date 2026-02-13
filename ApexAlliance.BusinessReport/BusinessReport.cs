using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.BusinessReport
{
    public class BusinessReport
    {
        public int id { get; set; }
        public string parent_asin { get; set; }
        public string child_asin { get; set; }
        public string title { get; set; }
        public int? sessions { get; set; }
        public decimal? session_percentage { get; set; }
        public int? page_views { get; set; }
        public decimal? page_views_percentage { get; set; }
        public decimal? buy_box_percentage { get; set; }
        public int? units_ordered { get; set; }
        public int? units_ordered_b2b { get; set; }
        public decimal? unit_session_percentage { get; set; }
        public decimal? unit_session_percentage_b2b { get; set; }
        public decimal? ordered_product_sales { get; set; }
        public decimal? ordered_product_sales_b2b { get; set; }
        public int? total_order_items { get; set; }
        public int? total_order_items_b2b { get; set; }
        public int? user_id { get; set; }
        public DateTime? added_date { get; set; }
        public DateTime? time { get; set; }

        public BizrepDb Db { get; set; }

        public BusinessReport()
        {
        }

        public BusinessReport(BizrepDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<BusinessReport> data)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO AsinReports_4 (parent_asin, child_asin, title, sessions, session_percentage, page_views, page_views_percentage, buy_box_percentage, units_ordered, units_ordered_b2b, unit_session_percentage, unit_session_percentage_b2b, ordered_product_sales, ordered_product_sales_b2b, total_order_items, total_order_items_b2b, user_id, added_date, time) VALUES ");
            List<string> Rows = new List<string>();
            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', {9}, '{10}', {11}, '{12}', {13}, '{14}', {15}, '{16}', '{17}', '{18}')",
                    item.parent_asin,
                    item.child_asin,
                    !string.IsNullOrEmpty(item.title) ? Regex.Replace(item.title.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : null,
                    item.sessions != null ? item.sessions.Value : 0,
                    item.session_percentage != null ? item.session_percentage.Value : 0,
                    item.page_views != null ? item.page_views.Value : 0,
                    item.page_views_percentage != null ? item.page_views_percentage.Value : 0,
                    item.buy_box_percentage != null ? item.buy_box_percentage.Value : 0,
                    item.units_ordered,
                    item.units_ordered_b2b != null ? item.units_ordered_b2b.ToString() : "NULL",
                    item.unit_session_percentage,
                    item.unit_session_percentage_b2b != null ? item.unit_session_percentage_b2b.ToString() : "NULL",
                    item.ordered_product_sales,
                    item.ordered_product_sales_b2b != null ? item.ordered_product_sales_b2b.ToString() : "NULL",
                    item.total_order_items,
                    item.total_order_items_b2b != null ? item.total_order_items_b2b.ToString() : "NULL",
                    item.user_id,
                    item.added_date.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.time.Value.ToString("yyyy-MM-dd")));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task BulkInsertOrDuplicateKeyUpdateAsync(List<BusinessReport> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO AsinReports_4 (
                    `parent_asin`, 
                    `child_asin`, 
                    `title`, 
                    `sessions`, 
                    `session_percentage`, 
                    `page_views`, 
                    `page_views_percentage`, 
                    `buy_box_percentage`, 
                    `units_ordered`, 
                    `units_ordered_b2b`, 
                    `unit_session_percentage`, 
                    `unit_session_percentage_b2b`, 
                    `ordered_product_sales`, 
                    `ordered_product_sales_b2b`, 
                    `total_order_items`, 
                    `total_order_items_b2b`, 
                    `user_id`, 
                    `added_date`, 
                    `time`
                ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', {9}, '{10}', {11}, '{12}', {13}, '{14}', {15}, '{16}', '{17}', '{18}')",
                    item.parent_asin,
                    item.child_asin,
                    !string.IsNullOrEmpty(item.title) ? Regex.Replace(item.title.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "") : null,
                    item.sessions != null ? item.sessions.Value : 0,
                    item.session_percentage != null ? item.session_percentage.Value : 0,
                    item.page_views != null ? item.page_views.Value : 0,
                    item.page_views_percentage != null ? item.page_views_percentage.Value : 0,
                    item.buy_box_percentage != null ? item.buy_box_percentage.Value : 0,
                    item.units_ordered,
                    item.units_ordered_b2b != null ? item.units_ordered_b2b.ToString() : "NULL",
                    item.unit_session_percentage,
                    item.unit_session_percentage_b2b != null ? item.unit_session_percentage_b2b.ToString() : "NULL",
                    item.ordered_product_sales,
                    item.ordered_product_sales_b2b != null ? item.ordered_product_sales_b2b.ToString() : "NULL",
                    item.total_order_items,
                    item.total_order_items_b2b != null ? item.total_order_items_b2b.ToString() : "NULL",
                    item.user_id,
                    item.added_date.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.time.Value.ToString("yyyy-MM-dd")));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE 
                    `parent_asin`=VALUES(`parent_asin`),
                    `child_asin`=VALUES(`child_asin`),
                    `title`=VALUES(`title`),
                    `sessions`=VALUES(`sessions`),
                    `session_percentage`=VALUES(`session_percentage`),
                    `page_views`=VALUES(`page_views`),
                    `page_views_percentage`=VALUES(`page_views_percentage`),
                    `buy_box_percentage`=VALUES(`buy_box_percentage`),
                    `units_ordered`=VALUES(`units_ordered`),
                    `units_ordered_b2b`=VALUES(`units_ordered_b2b`),
                    `unit_session_percentage`=VALUES(`unit_session_percentage`),
                    `unit_session_percentage_b2b`=VALUES(`unit_session_percentage_b2b`),
                    `ordered_product_sales`=VALUES(`ordered_product_sales`),
                    `ordered_product_sales_b2b`=VALUES(`ordered_product_sales_b2b`),
                    `total_order_items`=VALUES(`total_order_items`),
                    `total_order_items_b2b`=VALUES(`total_order_items_b2b`),
                    `user_id`=VALUES(`user_id`),
                    `added_date`=VALUES(`added_date`),
                    `time`=VALUES(`time`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteDataForLastWeekAsync()
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"DELETE FROM `AsinReports_4` WHERE `time` > '" + DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd") + "'";
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
