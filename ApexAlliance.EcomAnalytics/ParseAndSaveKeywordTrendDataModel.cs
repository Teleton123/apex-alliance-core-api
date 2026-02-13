using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.EcomAnalytics
{
    public class ParseAndSaveKeywordTrendDataModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public List<KeywordTrendDataItem> Keywords { get; set; }
    }

    public class KeywordTrendDataItem
    {
        public string Keyword { get; set; }
        public string Asin { get; set; }
    }
}
