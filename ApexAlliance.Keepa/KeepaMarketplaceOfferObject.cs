namespace ApexAlliance.Keepa
{
    public class KeepaMarketplaceOfferObject
    {
        public long? offerId { get; set; }
        public long? lastSeen { get; set; }
        public string sellerId { get; set; }
        public bool? isPrime { get; set; }
        public bool? isFBA { get; set; }
        public bool? isMAP { get; set; }
        public bool? isShippable { get; set; }
        public bool? isAddonItem { get; set; }
        public bool? isPreorder { get; set; }
        public bool? isWarehouseDeal { get; set; }
        public bool? isScam { get; set; }
        public bool? shipsFromChina { get; set; }
        public bool? isAmazon { get; set; }
        public bool? isPrimeExcl { get; set; }
        public long? coupon { get; set; }
        public long? condition { get; set; }
        public string conditionComment { get; set; }
        public long[] offerCSV { get; set; }
        public long[] primeExclCSV { get; set; }
    }
}
