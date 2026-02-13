using ApexAlliance.DBs;

namespace ApexAlliance.Amazon.Profile
{
    public class AmazonProfile
    {
        public int profile_id { get; set; }
        public string profile_name { get; set; }
        public string seller_id { get; set; }
        public string auth_token { get; set; }
        public string access_key { get; set; }
        public string secret_key { get; set; }
        public string store_url { get; set; }
        public string mws_endpoint { get; set; }
        public bool is_active { get; set; }
        public string market_placeID { get; set; }
        public string mcid { get; set; }

        public TccDb Db { get; set; }

        public AmazonProfile()
        {
        }

        public AmazonProfile(TccDb db)
        {
            Db = db;
        }
    }
}
