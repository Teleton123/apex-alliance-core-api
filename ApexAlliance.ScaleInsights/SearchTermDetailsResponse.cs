using System;
using System.Collections.Generic;
using System.Text;

namespace ApexAlliance.ScaleInsights
{
    public class SearchTermDetailsResponse
    {
        public List<SearchTermDetailsDataItem> Data { get; set; }
        public int Total { get; set; }
    }

    public class SearchTermDetailsDataItem
    {
        public decimal? ACOS { get; set; }
        public long? AdGroupId { get; set; }
        public string AdGroupName { get; set; }
        public long? CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int? Clicks { get; set; }
        public decimal? Conversion { get; set; }
        public decimal? Cost { get; set; }
        public decimal? CostPerClick { get; set; }
        public decimal? CurrentBid { get; set; }
        public string Keyword { get; set; }
        public long? KeywordId { get; set; }
        public string LastDate { get; set; }
        public string MatchType { get; set; }
        public int? Orders { get; set; }
        public decimal? ROAS { get; set; }
        public decimal? Sales { get; set; }
        public string State { get; set; }
        public int? Units { get; set; }
    }
}
