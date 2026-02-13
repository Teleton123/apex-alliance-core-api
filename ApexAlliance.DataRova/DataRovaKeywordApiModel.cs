namespace ApexAlliance.DataRova
{
    public class DataRovaKeywordApiModel
    {
        public string keyword { get; set; }
        public int? clicks { get; set; }
        public int? sales { get; set; }
        public decimal? conv_rate { get; set; }
        public string top_asin { get; set; }
        public int? top_asin_weekly_sales { get; set; }
        public int? top_asin_weekly_clicks { get; set; }
        public decimal? top_asin_conv_rate { get; set; }
        public decimal? four_week { get; set; }
        public decimal? sales_dist { get; set; }
        public int? daily_giveaway { get; set; }
        public long? organic_rank { get; set; }
        public long? sponsored_rank { get; set; }
        public int? asinsInTop10 { get; set; }
    }
}
