using System;

namespace ApexAlliance.Amazon.Review.DTOs
{
    public class ReviewDto
    {
        public string ReviewId { get; set; }
        public string Asin { get; set; }
        public string Marketplace { get; set; }
        public DateTime Date { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public bool Verified { get; set; }
        public string Author { get; set; }
        public string Url { get; set; }
        public string AuthorId { get; set; }
        public int TextLength { get; set; }
    }
}
