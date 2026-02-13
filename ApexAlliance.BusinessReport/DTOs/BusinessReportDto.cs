namespace ApexAlliance.BusinessReport.DTOs
{
    public class BusinessReportDto
    {
        public string ParentAsin { get; set; }
        public string ChildAsin { get; set; }
        public string Title { get; set; }
        public int? Sessions { get; set; }
        public decimal? SessionPercentage { get; set; }
        public int? PageViews { get; set; }
        public decimal? PageViewsPercentage { get; set; }
        public decimal? BuyBoxPercentage { get; set; }
        public int? UnitsOrdered { get; set; }
        public int? UnitsOrderedB2B { get; set; }
        public decimal? UnitSessionPercentage { get; set; }
        public decimal? UnitSessionPercentageB2B { get; set; }
        public decimal? OrderedProductSales { get; set; }
        public decimal? OrderedProductSalesB2B { get; set; }
        public int? TotalOrderItems { get; set; }
        public int? TotalOrderItemsB2B { get; set; }
        public int? UserId { get; set; }
        public string Time { get; set; }
    }
}
