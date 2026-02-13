using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights
{
    public class PlacementsResponse
    {
        public List<PlacementsResponseDataItem> Data { get; set; }
        public int Total { get; set; }
    }

    public class PlacementsResponseDataItem
    {
        public long? CampaignID { get; set; }
        public string CampaignName { get; set; }
        public string State { get; set; }
        public string Type { get; set; }
        public int? PlacementType { get; set; }
        public string Placement { get; set; }
        public int? Impressions { get; set; }
        public int? Clicks { get; set; }
        public decimal? Sales { get; set; }
        public decimal? Spent { get; set; }
        public int? Orders { get; set; }
        public int? Units { get; set; }
        public decimal? ACOS { get; set; }
        public decimal? Conversion { get; set; }
        public decimal? CostPerClick { get; set; }
        public decimal? ClickThroughRate { get; set; }
        public decimal? ROAS { get; set; }
    }
}
