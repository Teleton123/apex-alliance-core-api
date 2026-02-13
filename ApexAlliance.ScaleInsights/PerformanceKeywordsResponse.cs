using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights
{
    public class PerformanceKeywordsResponse
    {
        public List<PerformanceKeywordsResponseDataItem> Data { get; set; }
        public int Total { get; set; }
    }

    public class PerformanceKeywordsResponseDataItem
    {
        public decimal? ACOS { get; set; }
        public bool ASINType { get; set; }
        public long? AdGroupId { get; set; }
        public string AdGroupName { get; set; }
        public string AssociatedASIN { get; set; }
        public bool AutoType { get; set; }
        public string CampaignName { get; set; }
        public decimal? ClickThroughRate { get; set; }
        public int? Clicks { get; set; }
        public decimal? Conversion { get; set; }
        public decimal? CostOfGoodsSold { get; set; }
        public decimal? CostPerClick { get; set; }
        public decimal? CurrentBid { get; set; }
        public decimal? BreakEvenBid { get; set; }
        public decimal? FBAFees { get; set; }
        public int? Impressions { get; set; }
        public string Keyword { get; set; }
        public long? KeywordId { get; set; }
        public string KeywordIdString { get; set; }
        public string LastDate { get; set; }
        public string MatchType { get; set; }
        public int? Orders { get; set; }
        public decimal? Payout { get; set; }
        public decimal? Profit { get; set; }
        public decimal? ROAS { get; set; }
        public decimal? Sales { get; set; }
        public decimal? Spent { get; set; }
        public int? SponsoredType { get; set; }
        public string SponsoredTypeText { get; set; }
        public string State { get; set; }
        public bool TargetType { get; set; }
        public int? Units { get; set; }
        public decimal? VATTax { get; set; }
    }
}
