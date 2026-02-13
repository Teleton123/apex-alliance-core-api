using System;
using System.Collections.Generic;
using System.Text;

namespace ApexAlliance.ScaleInsights
{
    public class ParseAndSaveChangeLogsModel
    {
        public List<ParseAndSaveChangeLogsModelAccount> Accounts { get; set; }
    }

    public class ParseAndSaveChangeLogsModelAccount
    {
        public string ScaleInsightsUserName { get; set; }
        public string ScaleInsightsPassword { get; set; }
        public string StartDate { get; set; }
        public int? StoreId { get; set; }
    }
}
