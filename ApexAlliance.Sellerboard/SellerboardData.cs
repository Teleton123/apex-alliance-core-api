using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Sellerboard
{
    public class SellerboardData
    {
        public int id { get; set; }
        public string ref_id { get; set; }
        public string date { get; set; }
        public string asin { get; set; }
        public int user_id { get; set; }
        public decimal? sales { get; set; }
        public decimal? sales_organic { get; set; }
        public decimal? sales_ppc { get; set; }
        public int? units { get; set; }
        public int? units_organic { get; set; }
        public int? units_ppc { get; set; }
        public int? refunds { get; set; }
        public decimal? promo { get; set; }
        public decimal? advertising_cost { get; set; }
        public decimal? advertising_cost_sp { get; set; }
        public decimal? advertising_cost_sb { get; set; }
        public decimal? advertising_cost_sbv { get; set; }
        public decimal? advertising_cost_sd { get; set; }
        public decimal? shipping { get; set; }
        public decimal? refund_cost { get; set; }
        public decimal? amazon_fees { get; set; }
        public decimal? estimated_payout { get; set; }
        public decimal? cost_of_goods { get; set; }
        public decimal? vat { get; set; }
        public decimal? gross_profit { get; set; }
        public decimal? expenses { get; set; }
        public decimal? net_profit { get; set; }
        public decimal? real_acos { get; set; }
        public decimal? refunds_percent { get; set; }
        public decimal? sellable_returns { get; set; }
        public decimal? margin { get; set; }
        public decimal? roi { get; set; }
        public DateTime added_on { get; set; }


        public SellerboardDb Db { get; set; }

        public SellerboardData() { }

        public SellerboardData(SellerboardDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<SellerboardData> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO sb_data (
                `ref_id`,
                `date`,
                `asin`,
                `user_id`,
                `sales`,
                `sales_organic`,
                `sales_ppc`,
                `units`,
                `units_organic`,
                `units_ppc`,
                `refunds`,
                `promo`,
                `advertising_cost`,
                `advertising_cost_sp`,
                `advertising_cost_sb`,
                `advertising_cost_sbv`,
                `advertising_cost_sd`,
                `shipping`,
                `refund_cost`,
                `amazon_fees`,
                `estimated_payout`,
                `cost_of_goods`,
                `vat`,
                `gross_profit`,
                `expenses`,
                `net_profit`,
                `real_acos`,
                `refunds_percent`,
                `sellable_returns`,
                `margin`,
                `roi`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25}, {26}, {27}, {28}, {29}, {30})",
                    item.ref_id,
                    item.date,
                    item.asin,
                    item.user_id.ToString(),
                    item.sales != null ? item.sales.ToString() : "NULL",
                    item.sales_organic != null ? item.sales_organic.ToString() : "NULL",
                    item.sales_ppc != null ? item.sales_ppc.ToString() : "NULL",
                    item.units != null ? item.units.ToString() : "NULL",
                    item.units_organic != null ? item.units_organic.ToString() : "NULL",
                    item.units_ppc != null ? item.units_ppc.ToString() : "NULL",
                    item.refunds != null ? item.refunds.ToString() : "NULL",
                    item.promo != null ? item.promo.ToString() : "NULL",
                    item.advertising_cost != null ? item.advertising_cost.ToString() : "NULL",
                    item.advertising_cost_sp != null ? item.advertising_cost_sp.ToString() : "NULL",
                    item.advertising_cost_sb != null ? item.advertising_cost_sb.ToString() : "NULL",
                    item.advertising_cost_sbv != null ? item.advertising_cost_sbv.ToString() : "NULL",
                    item.advertising_cost_sd != null ? item.advertising_cost_sd.ToString() : "NULL",
                    item.shipping != null ? item.shipping.ToString() : "NULL",
                    item.refund_cost != null ? item.refund_cost.ToString() : "NULL",
                    item.amazon_fees != null ? item.amazon_fees.ToString() : "NULL",
                    item.estimated_payout != null ? item.estimated_payout.ToString() : "NULL",
                    item.cost_of_goods != null ? item.cost_of_goods.ToString() : "NULL",
                    item.vat != null ? item.vat.ToString() : "NULL",
                    item.gross_profit != null ? item.gross_profit.ToString() : "NULL",
                    item.expenses != null ? item.expenses.ToString() : "NULL",
                    item.net_profit != null ? item.net_profit.ToString() : "NULL",
                    item.real_acos != null ? item.real_acos.ToString() : "NULL",
                    item.refunds_percent != null ? item.refunds_percent.ToString() : "NULL",
                    item.sellable_returns != null ? item.sellable_returns.ToString() : "NULL",
                    item.margin != null ? item.margin.ToString() : "NULL",
                    item.roi != null ? item.roi.ToString() : "NULL"
                ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `ref_id`=VALUES(`ref_id`),
                    `date`=VALUES(`date`),
                    `asin`=VALUES(`asin`),
                    `user_id`=VALUES(`user_id`),
                    `sales`=VALUES(`sales`),
                    `sales_organic`=VALUES(`sales_organic`),
                    `sales_ppc`=VALUES(`sales_ppc`),
                    `units`=VALUES(`units`),
                    `units_organic`=VALUES(`units_organic`),
                    `units_ppc`=VALUES(`units_ppc`),
                    `refunds`=VALUES(`refunds`),
                    `promo`=VALUES(`promo`),
                    `advertising_cost`=VALUES(`advertising_cost`),
                    `advertising_cost_sp`=VALUES(`advertising_cost_sp`),
                    `advertising_cost_sb`=VALUES(`advertising_cost_sb`),
                    `advertising_cost_sbv`=VALUES(`advertising_cost_sbv`),
                    `advertising_cost_sd`=VALUES(`advertising_cost_sd`),
                    `shipping`=VALUES(`shipping`),
                    `refund_cost`=VALUES(`refund_cost`),
                    `amazon_fees`=VALUES(`amazon_fees`),
                    `estimated_payout`=VALUES(`estimated_payout`),
                    `cost_of_goods`=VALUES(`cost_of_goods`),
                    `vat`=VALUES(`vat`),
                    `gross_profit`=VALUES(`gross_profit`),
                    `expenses`=VALUES(`expenses`),
                    `net_profit`=VALUES(`net_profit`),
                    `real_acos`=VALUES(`real_acos`),
                    `refunds_percent`=VALUES(`refunds_percent`),
                    `sellable_returns`=VALUES(`sellable_returns`),
                    `margin`=VALUES(`margin`),
                    `roi`=VALUES(`roi`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
