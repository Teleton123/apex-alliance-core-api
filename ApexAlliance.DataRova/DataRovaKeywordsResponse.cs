using System.Collections.Generic;

namespace ApexAlliance.DataRova
{
    public class DataRovaKeywordsResponse
    {
        public string status { get; set; }
        public DataRovaKeywordsResponseData? data { get; set; }
    }

    public class DataRovaKeywordsResponseData
    {
        public DataRovaKeywordsResponseDataLatestWeek? latestWeek { get; set; }
        public List<DataRovaKeywordApiModel> keywords { get; set; }
    }

    public class DataRovaKeywordsResponseDataLatestWeek
    {
        public int? sales { get; set; }
        public string date { get; set; }
        public decimal? conversion { get; set; }
    }
}
