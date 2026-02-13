using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class SearchTermDetail
    {
        public int id { get; set; }
        public string date { get; set; }
        public string asin { get; set; }
        public string search_term { get; set; }
        public decimal? acos { get; set; }
        public long? ad_group_id { get; set; }
        public string ad_group_name { get; set; }
        public long? campaign_id { get; set; }
        public string campaign_name { get; set; }
        public int? clicks { get; set; }
        public decimal? conversion { get; set; }
        public decimal? cost { get; set; }
        public decimal? cost_per_click { get; set; }
        public decimal? current_bid { get; set; }
        public string keyword { get; set; }
        public long? keyword_id { get; set; }
        public string last_date { get; set; }
        public string match_type { get; set; }
        public int? orders { get; set; }
        public decimal? roas { get; set; }
        public decimal? sales { get; set; }
        public string state { get; set; }
        public int? units { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public SearchTermDetail() { }

        public SearchTermDetail(ScaleInsightsDb db)
        {
            Db = db;
        }

        public void BulkInserOrDuplicateKeyUpdate(List<SearchTermDetail> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO kw_search_term_detail (
                `date`,
                `asin`,
                `search_term`,
                `acos`,
                `ad_group_id`,
                `ad_group_name`,
                `campaign_id`,
                `campaign_name`,
                `clicks`,
                `conversion`,
                `cost`,
                `cost_per_click`,
                `current_bid`,
                `keyword`,
                `keyword_id`,
                `last_date`,
                `match_type`,
                `orders`,
                `roas`,
                `sales`,
                `state`,
                `units`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22})",
                    DataHelpers.GetString(item.date),
                    DataHelpers.GetString(item.asin),
                    item.search_term != null ? "'" + item.search_term + "'" : "NULL",
                    DataHelpers.GetDecimal(item.acos),
                    DataHelpers.GetInt64(item.ad_group_id),
                    DataHelpers.GetString(item.ad_group_name),
                    DataHelpers.GetInt64(item.campaign_id),
                    DataHelpers.GetString(item.campaign_name),
                    DataHelpers.GetInt32(item.clicks),
                    DataHelpers.GetDecimal(item.conversion),
                    DataHelpers.GetDecimal(item.cost),
                    DataHelpers.GetDecimal(item.cost_per_click),
                    DataHelpers.GetDecimal(item.current_bid),
                    DataHelpers.GetString(item.keyword),
                    DataHelpers.GetInt64(item.keyword_id),
                    DataHelpers.GetString(item.last_date),
                    DataHelpers.GetString(item.match_type),
                    DataHelpers.GetInt32(item.orders),
                    DataHelpers.GetDecimal(item.roas),
                    DataHelpers.GetDecimal(item.sales),
                    DataHelpers.GetString(item.state),
                    DataHelpers.GetInt32(item.units),
                    DataHelpers.GetInt32(item.store_id)
                    ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `date`=VALUES(`date`),
                    `asin`=VALUES(`asin`),
                    `search_term`=VALUES(`search_term`),
                    `acos`=VALUES(`acos`),
                    `ad_group_id`=VALUES(`ad_group_id`),
                    `ad_group_name`=VALUES(`ad_group_name`),
                    `campaign_id`=VALUES(`campaign_id`),
                    `campaign_name`=VALUES(`campaign_name`),
                    `clicks`=VALUES(`clicks`),
                    `conversion`=VALUES(`conversion`),
                    `cost`=VALUES(`cost`),
                    `cost_per_click`=VALUES(`cost_per_click`),
                    `current_bid`=VALUES(`current_bid`),
                    `keyword`=VALUES(`keyword`),
                    `keyword_id`=VALUES(`keyword_id`),
                    `last_date`=VALUES(`last_date`),
                    `match_type`=VALUES(`match_type`),
                    `orders`=VALUES(`orders`),
                    `roas`=VALUES(`roas`),
                    `sales`=VALUES(`sales`),
                    `state`=VALUES(`state`),
                    `units`=VALUES(`units`),
                    `store_id`=VALUES(`store_id`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
