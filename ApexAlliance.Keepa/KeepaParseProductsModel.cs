using System.Collections.Generic;

namespace ApexAlliance.Keepa
{
    public class KeepaParseProductsModel
    {
        public string ApiKey { get; set; }
        public string ApiUrl { get; set; }
        public int DomainId { get; set; }
        public string Locale { get; set; }
        public List<string> Asins { get; set; }
    }
}
