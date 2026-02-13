using System.Collections.Generic;

namespace ApexAlliance.Keepa
{
    public class KeepaProductsResponse
    {
        public long timestamp { get; set; }
        public long tokensLeft { get; set; }
        public long refillIn { get; set; }
        public long refillRate { get; set; }
        public decimal tokenFlowReduction { get; set; }
        public long tokensConsumed { get; set; }
        public long processingTimeInMs { get; set; }
        public List<KeepaProductObject> products { get; set; }
    }
}
