using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class SearchTerm
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string date { get; set; }
        public string sponsored { get; set; }
        public string search_term { get; set; }
        public int? impressions { get; set; }
        public int? clicks { get; set; }
        public int? orders { get; set; }
        public int? units { get; set; }
        public decimal? spend { get; set; }
        public decimal? sales { get; set; }
        public decimal? click_through_rate { get; set; }
        public decimal? cost_per_click { get; set; }
        public decimal? cost_per_order { get; set; }
        public decimal? conversion { get; set; }
        public decimal? acos { get; set; }
        public decimal? roas { get; set; }
        public decimal? profit { get; set; }
        public decimal? break_even_bid { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public SearchTerm() { }

        public SearchTerm(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<SearchTerm> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `kw_search_term_performance` (
                `asin`,
                `date`,
                `sponsored`,
                `search_term`,
                `impressions`,
                `clicks`,
                `orders`,
                `units`,
                `spend`,
                `sales`,
                `click_through_rate`,
                `cost_per_click`,
                `cost_per_order`,
                `conversion`,
                `acos`,
                `roas`,
                `profit`,
                `break_even_bid`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                string searchTerm = "NULL";
                if (item.search_term != null)
                {
                    searchTerm = Regex.Replace(item.search_term.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "");
                    if (searchTerm.EndsWith("\\"))
                    {
                        searchTerm += @"\";
                    }
                }

                Rows.Add(string.Format("('{0}', '{1}', '{2}', '{3}', {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18})",
                            item.asin,
                            item.date,
                            item.sponsored,
                            searchTerm,
                            item.impressions != null ? item.impressions.ToString() : "NULL",
                            item.clicks != null ? item.clicks.ToString() : "NULL",
                            item.orders != null ? item.orders.ToString() : "NULL",
                            item.units != null ? item.units.ToString() : "NULL",
                            item.spend != null ? item.spend.ToString() : "NULL",
                            item.sales != null ? item.sales.ToString() : "NULL",
                            item.click_through_rate != null ? item.click_through_rate.ToString() : "NULL",
                            item.cost_per_click != null ? item.cost_per_click.ToString() : "NULL",
                            item.cost_per_order != null ? item.cost_per_order.ToString() : "NULL",
                            item.conversion != null ? item.conversion.ToString() : "NULL",
                            item.acos != null ? item.acos.ToString() : "NULL",
                            item.roas != null ? item.roas.ToString() : "NULL",
                            item.profit != null ? item.profit.ToString() : "NULL",
                            item.break_even_bid != null ? item.break_even_bid.ToString() : "NULL",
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
            sCommand.Append("DELETE FROM `kw_search_term_performance` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " AND `date` IN (");
            sCommand.Append(string.Join(", ", datesToDeleteData));
            sCommand.Append(")");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
