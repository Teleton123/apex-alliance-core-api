using System.Collections.Generic;

namespace ApexAlliance.Sellerboard
{
    public class ProductSearchResponse
    {
        public List<ProductSearchResponseItem> results { get; set; }
    }

    public class ProductSearchResponseItem
    {
        public string ProductID { get; set; }
    }
}
