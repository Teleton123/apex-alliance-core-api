using ApexAlliance.DBs;

namespace ApexAlliance.PPC
{
    public class PPCAccountToParse
    {
        public int id { get; set; }
        public string name { get; set; }
        public bool parse_sponsoredProducts_advertisedProduct { get; set; }
        public bool parse_sponsoredBrands_campaign { get; set; }
        public bool parse_sponsoredBrandsVideo_campaign { get; set; }
        public bool parse_sponsoredDisplay_campaign { get; set; }
        public string entity_id { get; set; }

        public BizrepDb Db { get; set; }

        public PPCAccountToParse() 
        {
        }

        public PPCAccountToParse(BizrepDb db)
        {
            Db = db;
        }
    }
}
