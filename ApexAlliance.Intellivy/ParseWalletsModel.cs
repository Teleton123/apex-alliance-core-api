using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class ParseWalletsModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int StoreId { get; set; }
        public List<int?> CampaignIds { get; set; }
    }
}
