using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class CampaignsResponse
    {
        public List<CampaignsResponseDataItem> data { get; set; }
        public int count { get; set; }
    }

    public class CampaignsResponseDataItem
    {
        public int? id { get; set; }
        public string name { get; set; }
        public int? type { get; set; }
        public string type_name { get; set; }
        public List<string> keywords { get; set; }
        public string custom_link { get; set; }
        public string custom_review_page { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public int? duration { get; set; }
        public int? total { get; set; }
        public string currency_code { get; set; }
        public decimal? price { get; set; }
        public decimal? total_cashback_payed { get; set; }
        public decimal? final_total { get; set; }
        public string lifecycle { get; set; }
        public CampaignsResponseDataItemProductTest product_test { get; set; }
        public string url_rotator_id { get; set; }
        public CampaignsResponseDataItemUrlRotator url_rotator { get; set; }
        public string url_rotator_review { get; set; }
        public string invoice_url { get; set; }
        public int? questionnaires_count { get; set; }
        public int? claim_count { get; set; }
    }

    public class CampaignsResponseDataItemProductTest
    {
        public int? id { get; set; }
        public string marketplace { get; set; }
        public string country { get; set; }
        public string product_asin { get; set; }
        public string product_title { get; set; }
        public string link { get; set; }
    }

    public class CampaignsResponseDataItemUrlRotator
    {
        public string name { get; set; }
    }
}
