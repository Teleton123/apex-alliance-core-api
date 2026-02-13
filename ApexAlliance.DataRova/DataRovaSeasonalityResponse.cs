using System.Collections.Generic;

namespace ApexAlliance.DataRova
{
    public class DataRovaSeasonalityResponse
    {
        public string status { get; set; }
        public List<DataRovaSeasonalityApiModel> data { get; set; }
    }
}
