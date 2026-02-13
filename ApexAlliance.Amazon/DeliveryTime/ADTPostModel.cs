using System.Collections.Generic;

namespace ApexAlliance.Amazon.DeliveryTime
{
    public class ADTPostModel
    {
        public List<string> ASINs { get; set; }
        public string ZipCode { get; set; }
        public string Cookie { get; set; }
        public string AntiCsrfToken { get; set; }
    }
}
