namespace ApexAlliance.Amazon.Review.DTOs
{
    public class RatingByFeatureDto
    {
        public string Asin { get; set; }
        public string Marketplace { get; set; }
        public string Feature { get; set; }
        public decimal Rating { get; set; }
    }
}
