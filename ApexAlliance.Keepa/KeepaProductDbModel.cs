using ApexAlliance.DBs;
using ApexAlliance.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Keepa
{
    public class KeepaProductDbModel
    {
        public string ref_id { get; set; }
        public string locale { get; set; }
        public string image { get; set; }
        public string title { get; set; }
        public string bsr_current { get; set; }
        public string bsr_30_day_avg { get; set; }
        public string bsr_90_day_avg { get; set; }
        public string bsr_180_day_avg { get; set; }
        public string bsr_subcategory { get; set; }
        public string review_rating { get; set; }
        public string review_count { get; set; }
        public string review_count_30_day_avg { get; set; }
        public string review_count_90_day_avg { get; set; }
        public string review_count_180_day_avg { get; set; }
        public string offer_cnt_new_fba { get; set; }
        public string offer_cnt_new_fbm { get; set; }
        public string bb_price_current { get; set; }
        public string bb_price_30_day_avg { get; set; }
        public string bb_price_90_day_avg { get; set; }
        public string bb_price_180_day_avg { get; set; }
        public string subcategory { get; set; }
        public string categories_tree { get; set; }
        public string asin { get; set; }
        public string brand { get; set; }
        public string fba_fee { get; set; }
        public string root_category { get; set; }
        public DateTime added_on { get; set; }
        public long? packageHeight_cm { get; set; }
        public long? packageLength_cm { get; set; }
        public long? packageWidth_cm { get; set; }
        public long? packageWeight_g { get; set; }
        public long? itemHeight_cm { get; set; }
        public long? itemLength_cm { get; set; }
        public long? itemWidth_cm { get; set; }
        public long? itemWeight_g { get; set; }
        public string manufacturer { get; set; }
        public bool? has_reviews { get; set; }
        public string product_group { get; set; }
        public string part_number { get; set; }
        public string model { get; set; }
        public string color { get; set; }
        public string size { get; set; }
        public string edition { get; set; }
        public string format { get; set; }
        public long? package_quantity { get; set; }
        public bool? is_adult_product { get; set; }
        public bool? is_eligible_for_trade_in { get; set; }
        public bool? is_eligible_for_super_saver_shipping { get; set; }
        public bool? is_redirect_asin { get; set; }
        public bool? is_sns { get; set; }
        public int? availability_amazon { get; set; }
        public bool? new_price_is_map { get; set; }
        public string sales_rank_reference { get; set; }
        public bool? offers_successful { get; set; }
        public string live_offers_order { get; set; }

        public ReferenceDb Db { get; set; }

        public KeepaProductDbModel() { }

        public KeepaProductDbModel(ReferenceDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<KeepaProductDbModel> data)
        {
            using var cmd = Db.Connection.CreateCommand();

            List<string> Rows = new List<string>();
            StringBuilder sCommand = new StringBuilder("");
            sCommand.Append(@"INSERT INTO `new_t_PL_keepa` (
                `locale`,
                `image`,
                `title`,
                `bsr_current`,
                `bsr_30_day_avg`,
                `bsr_90_day_avg`,
                `bsr_180_day_avg`,
                `bsr_subcategory`,
                `review_rating`,
                `review_count`,
                `review_count_30_day_avg`,
                `review_count_90_day_avg`,
                `review_count_180_day_avg`,
                `offer_cnt_new_fba`,
                `offer_cnt_new_fbm`,
                `bb_price_current`,
                `bb_price_30_day_avg`,
                `bb_price_90_day_avg`,
                `bb_price_180_day_avg`,
                `subcategory`,
                `categories_tree`,
                `asin`,
                `brand`,
                `fba_fee`,
                `root_category`,
                `packageHeight_cm`,
                `packageLength_cm`,
                `packageWidth_cm`,
                `packageWeight_g`,
                `itemHeight_cm`,
                `itemLength_cm`,
                `itemWidth_cm`,
                `itemWeight_g`,
                `manufacturer`,
                `has_reviews`,
                `product_group`,
                `part_number`,
                `model`,
                `color`,
                `size`,
                `edition`,
                `format`,
                `package_quantity`,
                `is_adult_product`,
                `is_eligible_for_trade_in`,
                `is_eligible_for_super_saver_shipping`,
                `is_redirect_asin`,
                `is_sns`,
                `ref_id`,
                `availability_amazon`,
                `new_price_is_map`,
                `sales_rank_reference`,
                `offers_successful`,
                `live_offers_order`
            ) VALUES ");

            data.ForEach((item) =>
            {
                Rows.Add(string.Format("({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25}, {26}, {27}, {28}, {29}, {30}, {31}, {32}, {33}, {34}, {35}, {36}, {37}, {38}, {39}, {40}, {41}, {42}, {43}, {44}, {45}, {46}, {47}, {48}, {49}, {50}, {51}, {52}, {53})",
                    DataHelpers.GetString(item.locale),
                    DataHelpers.GetString(item.image),
                    DataHelpers.GetString(item.title),
                    DataHelpers.GetString(item.bsr_current),
                    DataHelpers.GetString(item.bsr_30_day_avg),
                    DataHelpers.GetString(item.bsr_90_day_avg),
                    DataHelpers.GetString(item.bsr_180_day_avg),
                    DataHelpers.GetString(item.bsr_subcategory),
                    DataHelpers.GetString(item.review_rating),
                    DataHelpers.GetString(item.review_count),
                    DataHelpers.GetString(item.review_count_30_day_avg),
                    DataHelpers.GetString(item.review_count_90_day_avg),
                    DataHelpers.GetString(item.review_count_180_day_avg),
                    DataHelpers.GetString(item.offer_cnt_new_fba),
                    DataHelpers.GetString(item.offer_cnt_new_fbm),
                    DataHelpers.GetString(item.bb_price_current),
                    DataHelpers.GetString(item.bb_price_30_day_avg),
                    DataHelpers.GetString(item.bb_price_90_day_avg),
                    DataHelpers.GetString(item.bb_price_180_day_avg),
                    DataHelpers.GetString(item.subcategory),
                    DataHelpers.GetString(item.categories_tree),
                    DataHelpers.GetString(item.asin),
                    DataHelpers.GetString(item.brand),
                    DataHelpers.GetString(item.fba_fee),
                    DataHelpers.GetString(item.root_category),
                    DataHelpers.GetInt64(item.packageHeight_cm),
                    DataHelpers.GetInt64(item.packageLength_cm),
                    DataHelpers.GetInt64(item.packageWidth_cm),
                    DataHelpers.GetInt64(item.packageWeight_g),
                    DataHelpers.GetInt64(item.itemHeight_cm),
                    DataHelpers.GetInt64(item.itemLength_cm),
                    DataHelpers.GetInt64(item.itemWidth_cm),
                    DataHelpers.GetInt64(item.itemWeight_g),
                    DataHelpers.GetString(item.manufacturer),
                    DataHelpers.GetBool(item.has_reviews),
                    DataHelpers.GetString(item.product_group),
                    DataHelpers.GetString(item.part_number),
                    DataHelpers.GetString(item.model),
                    DataHelpers.GetString(item.color),
                    DataHelpers.GetString(item.size),
                    DataHelpers.GetString(item.edition),
                    DataHelpers.GetString(item.format),
                    DataHelpers.GetInt64(item.package_quantity),
                    DataHelpers.GetBool(item.is_adult_product),
                    DataHelpers.GetBool(item.is_eligible_for_trade_in),
                    DataHelpers.GetBool(item.is_eligible_for_super_saver_shipping),
                    DataHelpers.GetBool(item.is_redirect_asin),
                    DataHelpers.GetBool(item.is_sns),
                    DataHelpers.GetString(item.ref_id),
                    DataHelpers.GetInt32(item.availability_amazon),
                    DataHelpers.GetBool(item.new_price_is_map),
                    DataHelpers.GetString(item.sales_rank_reference),
                    DataHelpers.GetBool(item.offers_successful),
                    DataHelpers.GetString(item.live_offers_order)));
            });

            sCommand.Append(string.Join(",\n", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
