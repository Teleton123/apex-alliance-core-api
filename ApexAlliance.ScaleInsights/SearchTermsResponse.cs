using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights
{
    public class SearchTermsResponse
    {
        public List<SearchTermsDataItem> Data { get; set; }
        public int Total { get; set; }
    }

    public class SearchTermsDataItem
    {
        public decimal? ACOS { get; set; }
        public string ASIN { get; set; }
        public decimal? BreakEvenBid { get; set; }
        public decimal? ClickThroughRate { get; set; }
        public int? Clicks { get; set; }
        public decimal? Conversion { get; set; }
        public decimal? CostOfGoodsSold { get; set; }
        public decimal? CostPerClick { get; set; }
        public decimal? CostPerOrder { get; set; }
        public decimal? FBAFees { get; set; }
        public int? Impressions { get; set; }
        public int? Orders { get; set; }
        public decimal? Profit { get; set; }
        public decimal? ROAS { get; set; }
        public decimal? Sales { get; set; }
        public string SearchTerm { get; set; }
        public decimal? Spent { get; set; }
        public int? SponsoredType { get; set; }
        public string SponsoredTypeText { get; set; }
        public int? Units { get; set; }
    }
}
