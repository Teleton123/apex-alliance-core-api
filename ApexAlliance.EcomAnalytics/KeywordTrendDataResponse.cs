using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.EcomAnalytics
{
    public class KeywordTrendDataResponse
    {
        public string status { get; set; }
        public KeywordTrendData data { get; set; }
    }

    public class KeywordTrendData
    {
        public List<string> arr_dates { get; set; }
        public List<int> arr_sales { get; set; }
        public List<int> arr_clicks { get; set; }
        public List<KeywordTrendTableData> tableData { get; set; }
    }

    public class KeywordTrendTableData
    {
        public string date { get; set; }
        public string search_term { get; set; }
        public int? total_clicks { get; set; }
        public int? total_conversions { get; set; }
        public string asin_1 { get; set; }
        public int? asin_1_clicks { get; set; }
        public int? asin_1_conversions { get; set; }
        public string asin_2 { get; set; }
        public int? asin_2_clicks { get; set; }
        public int? asin_2_conversions { get; set; }
        public string asin_3 { get; set; }
        public int? asin_3_clicks { get; set; }
        public int? asin_3_conversions { get; set; }
    }
}
