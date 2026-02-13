using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class VipCampaignsReponse
    {
        public List<VipCampaignsResponseDataItem> data { get; set; }
        public int count { get; set; }
    }

    public class VipCampaignsResponseDataItem
    {
        public long? id { get; set; }
        public string product_asin { get; set; }
        public string name { get; set; }
        public bool can_copy { get; set; }
        public string campaign_end { get; set; }
        public string campaign_start { get; set; }
        public string campaign_type { get; set; }
        public decimal? costs { get; set; }
        public string currency_code { get; set; }
        public int? duration { get; set; }
        public string keywords { get; set; }
        public string keywords_secondary { get; set; }
        public string keywords_fluff { get; set; }
        public string lifecycle { get; set; }
        public string marketplace_id { get; set; }
        public int? total { get; set; }
        public int? progress { get; set; }
        public string copy_url { get; set; }
        public string edit_url { get; set; }
        public string pause_url { get; set; }
        public string invoice_url { get; set; }
    }
}
