using System.Collections.Generic;

namespace ApexAlliance.Keepa
{
    public class KeepaStatisticsObject
    {
        public List<long> current { get; set; }
        public List<long> avg { get; set; }
        public List<long> avg30 { get; set; }
        public List<long> avg90 { get; set; }
        public List<long> avg180 { get; set; }
        public List<long> atIntervalStart { get; set; }
        public List<long[]> min { get; set; }
        public List<long[]> max { get; set; }
        public List<long[]> minInInterval { get; set; }
        public List<long[]> maxInInterval { get; set; }
        public List<long> outOfStockPercentageInInterval { get; set; }
        public List<long> outOfStockPercentage30 { get; set; }
        public List<long> outOfStockPercentage90 { get; set; }
        public long? lastOffersUpdate { get; set; }
        public long? salesRankDrops30 { get; set; }
        public long? salesRankDrops90 { get; set; }
        public long? salesRankDrops180 { get; set; }
        public long? totalOfferCount { get; set; }
        public List<long> lightningDealInfo { get; set; }

        //BuyBox properties
        public string buyBoxSellerId { get; set; }
        public long? buyBoxPrice { get; set; }
        public long? buyBoxShipping { get; set; }
        public bool? buyBoxIsUnqualified { get; set; }
        public bool? buyBoxIsShippable { get; set; }
        public bool? buyBoxIsPreorder { get; set; }
        public bool? buyBoxIsBackorder { get; set; }
        public bool? buyBoxIsFBA { get; set; }
        public bool? buyBoxIsAmazon { get; set; }
        public bool? buyBoxIsMAP { get; set; }
        public bool? buyBoxMinOrderQuantity { get; set; }
        public bool? buyBoxMaxOrderQuantity { get; set; }
        public string buyBoxAvailabilityMessage { get; set; }
        public string buyBoxShippingCountry { get; set; }
        public bool? buyBoxIsPrimeExclusive { get; set; }
        public bool? buyBoxIsPrimeEligible { get; set; }
        public bool? buyBoxIsPrimePantry { get; set; }
        //buyBoxStats not added
        //buyBoxUsedStats not added
        public long? buyBoxUsedPrice { get; set; }
        public long? buyBoxUsedShipping { get; set; }
        public string buyBoxUsedSellerId { get; set; }
        public bool? buyBoxUsedIsFBA { get; set; }
        public int? buyBoxUsedCondition { get; set; }

        //Offers properties
        public long? retrievedOfferCount { get; set; }
        public bool? isAddonItem { get; set; }
        public List<string> sellerIdsLowestFBA { get; set; }
        public List<string> sellerIdsLowestFBM { get; set; }
        public long? offerCountFBA { get; set; }
        public long? offerCountFBM { get; set; }
    }
}
