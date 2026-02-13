namespace ApexAlliance.Amazon.Feedback.DTOs
{
    public class FeedbackDto
    {
        public string Date { get; set; }
        public int? Rating { get; set; }
        public string OrderId { get; set; }
        public string Comments { get; set; }
        public string ResponseComments { get; set; }
        public int UserId { get; set; }
    }
}
