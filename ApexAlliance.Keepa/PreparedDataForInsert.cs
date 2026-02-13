using System.Collections.Generic;

namespace ApexAlliance.Keepa
{
    public class PreparedDataForInsert
    {
        public List<KeepaProductDbModel> Products { get; set; }
        public List<KeepaProductFrequentlyBoughtTogether> FbtItems { get; set; }
        public List<KeepaProductPromotionDbModel> Promotions { get; set; }
        public List<KeepaProductVariationDbModel> Variations { get; set; }
        public List<KeepaProductEanListDbModel> EanList { get; set; }
        public List<KeepaProductUpcListDbModel> UpcList { get; set; }
    }
}
