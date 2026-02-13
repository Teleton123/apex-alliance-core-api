namespace ApexAlliance.Amazon.Review.DTOs
{
    public class RatingByStarDto
    {
        public string Asin { get; set; }
        public string Marketplace { get; set; }
        public int StarLevel { get; set; }
        public int GlobalRatingsCount { get; set; }
        public int GlobalReviewsCount { get; set; }
    }
}
