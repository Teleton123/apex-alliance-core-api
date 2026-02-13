using System.Collections.Generic;

namespace ApexAlliance.Sellerboard
{
    public class SellerboardDataItemResponse
    {
        public string status { get; set; }
        public bool is_totals { get; set; }
        public int start { get; set; }
        public int end { get; set; }
        public string sales { get; set; }
        public string salesOrganic { get; set; }
        public string salesPpc { get; set; }
        public string units { get; set; }
        public string unitsOrganic { get; set; }
        public string unitsPpc { get; set; }
        public string refunds { get; set; }
        public string promotionValue { get; set; }
        public string advertising { get; set; }
        public string shippingCost { get; set; }
        public string refundCostsTotal { get; set; }
        public string amazonFeesTotal { get; set; }
        public string estimatedPayOut { get; set; }
        public string productCosts { get; set; }
        public string salesCosts { get; set; }
        public string vatCosts { get; set; }
        public string grossProfit { get; set; }
        public string expensesTotal { get; set; }
        public string netProfit { get; set; }
        public string realACOS { get; set; }
        public string refundsAmountPercent { get; set; }
        public string SellableReturns { get; set; }
        public string margin { get; set; }
        public string roi { get; set; }
        public List<AdvertisingDetailsItem> advertisingDetails { get; set; }
        public List<AmazonFee> amazonFees { get; set; }
        public List<RefundCost> refundCosts { get; set; }
    }

    public class AdvertisingDetailsItem
    {
        public string name { get; set; }
        public string hint { get; set; }
        public decimal? amount { get; set; }
    }

    public class AmazonFee
    {
        public string hint_name { get; set; }
        public string hint { get; set; }
        public string name { get; set; }
        public decimal? amount { get; set; }
    }

    public class RefundCost
    {
        public string key { get; set; }
        public string name { get; set; }
        public string hint { get; set; }
        public decimal? amount { get; set; }
    }
}
