using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights
{
    public class ParseAndSaveScaleInsightsDataModel
    {
        public string ScaleInsightsUserName { get; set; }
        public string ScaleInsightsPassword { get; set; }
        public int StoreId { get; set; }
        public List<ParseAndSaveScaleInsightsDataModelItem> Items { get; set; }
    }

    public class ParseAndSaveScaleInsightsDataModelItem
    {
        public string ASIN { get; set; }
        public string StartDate { get; set; }
    }
}
