using System.Collections.Generic;

namespace ApexAlliance.DataRova
{
    public class DataRovaProjectsResponse
    {
        public string status { get; set; }
        public List<DataRovaProjectApiModel> data { get; set; }
    }
}
