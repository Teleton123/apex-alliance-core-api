using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.CogsBySubShipment
{
    public class CogsBySubShipment
    {
        public string sub_shipment_id { get; set; }
        public string shipment_id { get; set; }
        public string date { get; set; }
        public string product { get; set; }
        public int? quantity { get; set; }
        public decimal? ss_volume { get; set; }
        public decimal? product_cost { get; set; }
        public string final_destination { get; set; }
        public string sub_shipment_status { get; set; }
        public decimal? shipment_costs { get; set; }
        public decimal? total_landed_costs { get; set; }
        public decimal? product_cost_per_unit { get; set; }
        public decimal? transport_cost_per_unit { get; set; }
        public decimal? shipment_cost_per_unit { get; set; }
        public decimal? total_landed_unit_cost { get; set; }
        public decimal? volumetric_cost_per_cf { get; set; }
        public string review_status { get; set; }
        public string asin { get; set; }
        public DateTime? added_date { get; set; }

        public ReferenceDb Db { get; set; }

        public CogsBySubShipment() { }

        public CogsBySubShipment(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInserOrDuplicateKeyUpdateAsync(List<CogsBySubShipment> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO cogs_by_subshipment (
                `sub_shipment_id`,
                `shipment_id`,
                `date`,
                `product`,
                `quantity`,
                `ss_volume`,
                `product_cost`,
                `final_destination`,
                `sub_shipment_status`,
                `shipment_costs`,
                `total_landed_costs`,
                `product_cost_per_unit`,
                `transport_cost_per_unit`,
                `shipment_cost_per_unit`,
                `total_landed_unit_cost`,
                `volumetric_cost_per_cf`,
                `review_status`,
                `asin`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17})",
                    !string.IsNullOrEmpty(item.sub_shipment_id) ? "'" + item.sub_shipment_id + "'" : "NULL",
                    !string.IsNullOrEmpty(item.shipment_id) ? "'" + item.shipment_id + "'" : "NULL",
                    !string.IsNullOrEmpty(item.date) ? "'" + item.date + "'" : "NULL",
                    !string.IsNullOrEmpty(item.product) ? "'" + item.product + "'" : "NULL",
                    item.quantity != null ? item.quantity.ToString() : "NULL",
                    item.ss_volume != null ? item.ss_volume.ToString() : "NULL",
                    item.product_cost != null ? item.product_cost.ToString() : "NULL",
                    !string.IsNullOrEmpty(item.final_destination) ? "'" + item.final_destination + "'" : "NULL",
                    !string.IsNullOrEmpty(item.sub_shipment_status) ? "'" + item.sub_shipment_status + "'" : "NULL",
                    item.shipment_costs != null ? item.shipment_costs.ToString() : "NULL",
                    item.total_landed_costs != null ? item.total_landed_costs.ToString() : "NULL",
                    item.product_cost_per_unit != null ? item.product_cost_per_unit.ToString() : "NULL",
                    item.transport_cost_per_unit != null ? item.transport_cost_per_unit.ToString() : "NULL",
                    item.shipment_cost_per_unit != null ? item.shipment_cost_per_unit.ToString() : "NULL",
                    item.total_landed_unit_cost != null ? item.total_landed_unit_cost.ToString() : "NULL",
                    item.volumetric_cost_per_cf != null ? item.volumetric_cost_per_cf.ToString() : "NULL",
                    !string.IsNullOrEmpty(item.review_status) ? "'" + item.review_status + "'" : "NULL",
                    !string.IsNullOrEmpty(item.asin) ? "'" + item.asin + "'" : "NULL"
                ));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append("\n");
            sCommand.Append(@"ON DUPLICATE KEY UPDATE
                    `sub_shipment_id`=VALUES(`sub_shipment_id`),
                    `shipment_id`=VALUES(`shipment_id`),
                    `date`=VALUES(`date`),
                    `product`=VALUES(`product`),
                    `quantity`=VALUES(`quantity`),
                    `ss_volume`=VALUES(`ss_volume`),
                    `product_cost`=VALUES(`product_cost`),
                    `final_destination`=VALUES(`final_destination`),
                    `sub_shipment_status`=VALUES(`sub_shipment_status`),
                    `shipment_costs`=VALUES(`shipment_costs`),
                    `total_landed_costs`=VALUES(`total_landed_costs`),
                    `product_cost_per_unit`=VALUES(`product_cost_per_unit`),
                    `transport_cost_per_unit`=VALUES(`transport_cost_per_unit`),
                    `shipment_cost_per_unit`=VALUES(`shipment_cost_per_unit`),
                    `total_landed_unit_cost`=VALUES(`total_landed_unit_cost`),
                    `volumetric_cost_per_cf`=VALUES(`volumetric_cost_per_cf`),
                    `review_status`=VALUES(`review_status`),
                    `asin`=VALUES(`asin`)");
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
