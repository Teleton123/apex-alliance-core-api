using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class OrdersResponse
    {
        public List<OrdersResponseDataItem> data { get; set; }
        public int count { get; set; }
    }

    public class OrdersResponseDataItem
    {
        public int id { get; set; }
        public string orderId { get; set; }
        public string created_at { get; set; }
    }
}
