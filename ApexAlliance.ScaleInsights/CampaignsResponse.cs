using System;
using System.Collections.Generic;
using System.Text;

namespace ApexAlliance.ScaleInsights
{
    public class CampaignsResponse
    {
        public List<CampaignsResponseDataItem> Data { get; set; }
        public int Total { get; set; }
    }

    public class CampaignsResponseDataItem
    {
        public decimal? ACOS { get; set; }
        public decimal? Budget { get; set; }
        public long? CampaignId { get; set; }
        public string CampaignIdString { get; set; }
        public string CampaignName { get; set; }
        public decimal? ClickThroughRate { get; set; }
        public int? Clicks { get; set; }
        public decimal? Conversion { get; set; }
        public decimal? CostPerClick { get; set; }
        public int? Impressions { get; set; }
        public int? Orders { get; set; }
        public decimal? ROAS { get; set; }
        public decimal? Sales { get; set; }
        public decimal? Spent { get; set; }
        public int? SponsoredType { get; set; }
        public string SponsoredTypeText { get; set; }
        public string State { get; set; }
        public string Type { get; set; }
        public int? Units { get; set; }
    }
}
