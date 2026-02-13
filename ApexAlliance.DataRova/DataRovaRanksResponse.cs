using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace ApexAlliance.DataRova
{
    public class DataRovaRanksResponse
    {
        public string status { get; set; }
        public DataRovaRanksResponseData data { get; set; }
    }

    public class DataRovaRanksResponseData
    {
        public List<JObject> responseData { get; set; }
        public List<string> dateRange { get; set; }
    }
}
