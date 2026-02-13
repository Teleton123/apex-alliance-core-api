using System.Collections.Generic;

namespace ApexAlliance.BrandAnalytics
{
    public class ParseAndSaveBaWeeklyDataModel
    {
        public List<string> ASINs { get; set; }
        public string Cookie { get; set; }
        public int? WeekNumber { get; set; }
        public int? Year { get; set; }
    }
}
