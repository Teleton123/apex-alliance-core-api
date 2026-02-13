using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class WalletsResponse
    {
        public List<WalletsResponseDataItem> data { get; set; }
        public int count { get; set; }
    }

    public class WalletsResponseDataItem
    {
        public string balance { get; set; }
        public string created_at { get; set; }
        public string currency_code { get; set; }
        public string description { get; set; }
        public int id { get; set; }
        public int? model_id { get; set; }
        public string model_type { get; set; }
        public string mutation { get; set; }
        public string remarks { get; set; }
        public WalletsResponseDataItemInvoice invoice { get; set; }
        public WalletsResponseDataItemModel model { get; set; }
    }

    public class WalletsResponseDataItemInvoice
    {
        public int? id { get; set; }
        public int? subject_id { get; set; }
        public string subject_type { get; set; }
        public string title { get; set; }
        public string url { get; set; }
    }

    public class WalletsResponseDataItemModel
    {
        public int? id { get; set; }
        public WalletsResponseDataItemInvoice invoice { get; set; }
    }
}
