using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class SalesTrend
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string date { get; set; }
        public decimal? referral_fees { get; set; }
        public decimal? fulfillment_fees { get; set; }
        public decimal? cost_of_goods { get; set; }
        public decimal? payout { get; set; }
        public decimal? profits { get; set; }
        public decimal? roi { get; set; }
        public decimal? margin { get; set; }
        public decimal? sales { get; set; }
        public decimal? refund_cost { get; set; }
        public decimal? ppc_cost { get; set; }
        public decimal? promotion_value { get; set; }
        public decimal? vat { get; set; }
        public int? orders { get; set; }
        public int? units { get; set; }
        public int? organic_orders { get; set; }
        public int? organic_units { get; set; }
        public int? sessions { get; set; }
        public decimal? conversions { get; set; }
        public decimal? unit_session { get; set; }
        public decimal? ppc_sales_percent { get; set; }
        public int? ppc_orders { get; set; }
        public int? ppc_units { get; set; }
        public decimal? ppc_sales { get; set; }
        public int? ppc_impressions { get; set; }
        public int? ppc_clicks { get; set; }
        public decimal? cost_per_click { get; set; }
        public decimal? ppc_conversions { get; set; }
        public decimal? acos { get; set; }
        public decimal? tacos { get; set; }
        public int? promotions { get; set; }
        public decimal? avg_sales_price { get; set; }
        public int? refunds { get; set; }
        public DateTime added_date { get; set; }
        public int? store_id { get; set; }

        public ScaleInsightsDb Db { get; set; }

        public SalesTrend() { }

        public SalesTrend(ScaleInsightsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<SalesTrend> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `sales_trend` (
                `asin`,
                `date`,
                `referral_fees`,
                `fulfillment_fees`,
                `cost_of_goods`,
                `payout`,
                `profits`,
                `roi`,
                `margin`,
                `sales`,
                `refund_cost`,
                `ppc_cost`,
                `promotion_value`,
                `vat`,
                `orders`,
                `units`,
                `organic_units`,
                `sessions`,
                `conversions`,
                `unit_session`,
                `ppc_sales_percent`,
                `ppc_orders`,
                `ppc_units`,
                `ppc_sales`,
                `ppc_impressions`,
                `ppc_clicks`,
                `cost_per_click`,
                `ppc_conversions`,
                `acos`,
                `tacos`,
                `promotions`,
                `avg_sales_price`,
                `refunds`,
                `organic_orders`,
                `store_id`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25}, {26}, {27}, {28}, {29}, {30}, {31}, {32}, {33}, {34})",
                    item.asin,
                    item.date,
                    item.referral_fees != null ? item.referral_fees.ToString() : "NULL",
                    item.fulfillment_fees != null ? item.fulfillment_fees.ToString() : "NULL",
                    item.cost_of_goods != null ? item.cost_of_goods.ToString() : "NULL",
                    item.payout != null ? item.payout.ToString() : "NULL",
                    item.profits != null ? item.profits.ToString() : "NULL",
                    item.roi != null ? item.roi.ToString() : "NULL",
                    item.margin != null ? item.margin.ToString() : "NULL",
                    item.sales != null ? item.sales.ToString() : "NULL",
                    item.refund_cost != null ? item.refund_cost.ToString() : "NULL",
                    item.ppc_cost != null ? item.ppc_cost.ToString() : "NULL",
                    item.promotion_value != null ? item.promotion_value.ToString() : "NULL",
                    item.vat != null ? item.vat.ToString() : "NULL",
                    item.orders != null ? item.orders.ToString() : "NULL",
                    item.units != null ? item.units.ToString() : "NULL",
                    item.organic_units != null ? item.organic_units.ToString() : "NULL",
                    item.sessions != null ? item.sessions.ToString() : "NULL",
                    item.conversions != null ? item.conversions.ToString() : "NULL",
                    item.unit_session != null ? item.unit_session.ToString() : "NULL",
                    item.ppc_sales_percent != null ? item.ppc_sales_percent.ToString() : "NULL",
                    item.ppc_orders != null ? item.ppc_orders.ToString() : "NULL",
                    item.ppc_units != null ? item.ppc_units.ToString() : "NULL",
                    item.ppc_sales != null ? item.ppc_sales.ToString() : "NULL",
                    item.ppc_impressions != null ? item.ppc_impressions.ToString() : "NULL",
                    item.ppc_clicks != null ? item.ppc_clicks.ToString() : "NULL",
                    item.cost_per_click != null ? item.cost_per_click.ToString() : "NULL",
                    item.ppc_conversions != null ? item.ppc_conversions.ToString() : "NULL",
                    item.acos != null ? item.acos.ToString() : "NULL",
                    item.tacos != null ? item.tacos.ToString() : "NULL",
                    item.promotions != null ? item.promotions.ToString() : "NULL",
                    item.avg_sales_price != null ? item.avg_sales_price.ToString() : "NULL",
                    item.refunds != null ? item.refunds.ToString() : "NULL",
                    item.organic_orders != null ? item.organic_orders.ToString() : "NULL",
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
            sCommand.Append("DELETE FROM `sales_trend` WHERE `asin`='" + asin + "' AND store_id = " + storeId.ToString() + " AND `date` IN (");
            sCommand.Append(string.Join(", ", datesToDeleteData));
            sCommand.Append(")");
            cmd.CommandText = sCommand.ToString();
            cmd.ExecuteNonQuery();
        }
    }
}
