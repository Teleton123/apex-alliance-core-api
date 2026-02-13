using Newtonsoft.Json;
using System.Collections.Generic;

namespace ApexAlliance.BrandAnalytics
{
    public class BaWeeklyDataResponse
    {
        [JsonProperty("status")]
        public int status { get; set; }

        [JsonProperty("partial")]
        public bool partial { get; set; }

        [JsonProperty("country")]
        public string country { get; set; }

        [JsonProperty("reportsV2")]
        public List<ReportsV2> reports { get; set; }
    }

    public class ReportsV2
    {
        [JsonProperty("type")]
        public string type { get; set; }

        [JsonProperty("id")]
        public string id { get; set; }

        [JsonProperty("totalItems")]
        public int total_items { get; set; }

        [JsonProperty("pageNumber")]
        public int page_number { get; set; }

        [JsonProperty("pageSize")]
        public int page_size { get; set; }

        [JsonProperty("rows")]
        public List<ReportsV2Row> rows { get; set; }
    }

    public class ReportsV2Row
    {
        [JsonProperty("qp-asin-one-day-shipping-cart-adds")]
        public string one_day_shipping_cart_adds { get; set; }

        [JsonProperty("qp-asin-cart-adds")]
        public string cart_adds { get; set; }

        [JsonProperty("qp-click-rate")]
        public string click_rate { get; set; }

        [JsonProperty("qp-asin-query-rank")]
        public string query_rank { get; set; }

        [JsonProperty("qp-asin-clicks")]
        public string clicks { get; set; }

        [JsonProperty("qp-asin-query-volume")]
        public string query_volume { get; set; }

        [JsonProperty("qp-asin-media-price-clicks")]
        public string median_price_clicks { get; set; }

        [JsonProperty("qp-asin-share-impressions")]
        public string share_impressions { get; set; }

        [JsonProperty("qp-asin-count-clicks")]
        public string count_clicks { get; set; }

        [JsonProperty("qp-asin-purchases")]
        public string purchases { get; set; }

        [JsonProperty("qp-asin-count-impressions")]
        public string count_impressions { get; set; }

        [JsonProperty("qp-asin-two-day-shipping-clicks")]
        public string two_day_shipping_clicks { get; set; }

        [JsonProperty("qp-asin-query")]
        public string query { get; set; }

        [JsonProperty("qp-asin-count-purchases")]
        public string count_purchases { get; set; }

        [JsonProperty("qp-asin-impressions")]
        public string impressions { get; set; }

        [JsonProperty("qp-asin-median-query-price-cart-adds")]
        public string median_query_price_cart_adds { get; set; }

        [JsonProperty("qp-asin-share-clicks")]
        public string share_clicks { get; set; }

        [JsonProperty("qp-asin-two-day-shipping-cart-adds")]
        public string two_day_shipping_cart_adds { get; set; }

        [JsonProperty("qp-asin-share-cart-adds")]
        public string share_cart_adds { get; set; }

        [JsonProperty("qp-asin-one-day-shipping-purchases")]
        public string one_day_shipping_purchases { get; set; }

        [JsonProperty("qp-asin-median-price-purchases")]
        public string median_price_purchases { get; set; }

        [JsonProperty("qp-asin-same-day-shipping-purchases")]
        public string same_day_shipping_purchases { get; set; }

        [JsonProperty("qp-asin-same-day-shipping-cart-adds")]
        public string same_day_shipping_cart_adds { get; set; }

        [JsonProperty("qp-asin-purchase-rate")]
        public string purchase_rate { get; set; }

        [JsonProperty("qp-asin-median-query-price-clicks")]
        public string median_query_price_clicks { get; set; }

        [JsonProperty("qp-asin-count-cart-adds")]
        public string count_cart_adds { get; set; }

        [JsonProperty("qp-asin-one-day-shipping-clicks")]
        public string one_day_shipping_clicks { get; set; }

        [JsonProperty("qp-asin-cart-add-rate")]
        public string cart_add_rate { get; set; }

        [JsonProperty("qp-asin-same-day-shipping-clicks")]
        public string same_day_shipping_clicks { get; set; }

        [JsonProperty("qp-asin-median-query-price-purchases")]
        public string median_query_price_purchases { get; set; }

        [JsonProperty("qp-asin-two-day-shipping-purchases")]
        public string two_day_shipping_purchases { get; set; }

        [JsonProperty("qp-asin-median-price-cart-adds")]
        public string median_price_cart_adds { get; set; }

        [JsonProperty("qp-asin-share-purchases")]
        public string share_purchases { get; set; }
    }
}
