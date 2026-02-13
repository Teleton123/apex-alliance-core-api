using RestSharp;
using System.Collections.Generic;

namespace ApexAlliance.Keepa
{
    public class KeepaProductObject
    {
        public long? productType { get; set; }
        public string asin { get; set; }
        public long? domainId { get; set; }
        public string title { get; set; }
        public long? trackingSince { get; set; }
        public long? listedSince { get; set; }
        public long? lastUpdate { get; set; }
        public long? lastRatingUpdate { get; set; }
        public long? lastPriceChange { get; set; }
        public long? lastEbayUpdate { get; set; }
        public string imagesCSV { get; set; }
        public long? rootCategory { get; set; }
        public List<long> categories { get; set; }
        public KeepaProductCategoryTreeObject[] categoryTree { get; set; }
        public string parentAsin { get; set; }
        public string variationCSV { get; set; }
        public List<string> frequentlyBoughtTogether { get; set; }
        public List<string> eanList { get; set; }
        public List<string> upcList { get; set; }
        public string manufacturer { get; set; }
        public string brand { get; set; }
        public string productGroup { get; set; }
        public string partNumber { get; set; }
        public string binding { get; set; }
        public long? numberOfItems { get; set; }
        public long? numberOfPages { get; set; }
        public long? publicationDate { get; set; }
        public long? releaseDate { get; set; }
        public string[,] contributors { get; set; }
        public string[,] languages { get; set; }
        public string model { get; set; }
        public string color { get; set; }
        public string size { get; set; }
        public string edition { get; set; }
        public string format { get; set; }
        public List<string> features { get; set; }
        public string description { get; set; }
        public long? packageHeight { get; set; }
        public long? packageLength { get; set; }
        public long? packageWidth { get; set; }
        public long? packageWeight { get; set; }
        public long? packageQuantity { get; set; }
        public long? itemHeight { get; set; }
        public long? itemLength { get; set; }
        public long? itemWidth { get; set; }
        public long? itemWeight { get; set; }
        public int? availabilityAmazon { get; set; }
        public List<long> availabilityAmazonDelay { get; set; }
        public List<long> ebayListingIds { get; set; }
        public bool? isAdultProduct { get; set; }
        public bool? launchpad { get; set; }
        public string audienceRating { get; set; }
        public bool? newPriceIsMAP { get; set; }
        public bool? isEligibleForTradeIn { get; set; }
        public bool? isEligibleForSuperSaverShipping { get; set; }
        public KeepaProductFbaFeesObject? fbaFees { get; set; }
        public List<KeepaProductVariationObject> variations { get; set; }
        public List<long> coupon { get; set; }
        public List<KeepaProductPromotionObject> promotions { get; set; }
        public KeepaStatisticsObject? stats { get; set; }
        public long? salesRankReference { get; set; }
        public List<long> salesRankReferenceHistory { get; set; }
        public Dictionary<string, List<long>> salesRanks { get; set; }
        public string rentalDetails { get; set; }
        public string rentalSellerId { get; set; }
        public KeepaProductRentalPriceObject? rentalPrices { get; set; }
        public List<KeepaMarketplaceOfferObject> offers { get; set; }
        public List<long> liveOffersOrder { get; set; }
        public List<string> buyBoxSellerIdHistory { get; set; }
        public List<string> buyBoxUsedHistory { get; set; }
        public bool? isRedirectASIN { get; set; }
        public bool? isSNS { get; set; }
        public bool? offersSuccessful { get; set; }
        public List<List<long>> csv { get; set; }
        public bool? hasReviews { get; set; }
    }

    public class KeepaProductCategoryTreeObject
    {
        public long? catId { get; set; }
        public string name { get; set; }
    }

    public class KeepaProductFbaFeesObject 
    {
        public decimal? pickAndPackFee { get; set; }
    }

    public class KeepaProductVariationObject
    {
        public string asin { get; set; }
        public List<KeepaProductVariationAttributeObject> attributes { get; set; }
    }

    public class KeepaProductVariationAttributeObject
    {
        public string dimension { get; set; }
        public string value { get; set; }
    }

    public class KeepaProductPromotionObject
    {
        public string type { get; set; }
        public int? amount { get; set; }
        public int? discountPercent { get; set; }
    }

    public class KeepaProductRentalPriceObject
    {
        public decimal? initialPrice { get; set; }
        public decimal? shortExtnPrice { get; set; }
        public decimal? longExtnPrice { get; set; }
        public decimal? fullPrice { get; set; }
    }
}
