using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class PerformanceKeywordHelpers
    {
        public static List<PerformanceKeyword> PreparePerformanceKeywordsForInsert(ScaleInsightsDb db, ParseAndSaveScaleInsightsDataModelItem item, string cookieString, int storeId)
        {
            var performanceKeywordsToInsert = new List<PerformanceKeyword>();
            new PerformanceKeyword(db).DeleteDataForLastSevenDays(item.ASIN, storeId);
            var performanceKeywordLastDateString = new PerformanceKeywordQuery(db).GetLastDateByAsin(item.ASIN, storeId);

            var performanceKeywordStartDate = DateTime.Parse(item.StartDate);
            if (performanceKeywordLastDateString != null)
            {
                performanceKeywordStartDate = DateTime.Parse(performanceKeywordLastDateString).AddDays(1);
            }
            var performanceKeywordEndDate = DateTime.Now.AddDays(-1);

            while (performanceKeywordStartDate <= performanceKeywordEndDate)
            {
                var dateToParse = performanceKeywordStartDate.ToString("yyyy-MM-dd");

                var performanceKeywordsResponse = GetPerformanceKeywords(cookieString, item.ASIN, dateToParse, dateToParse);
                if (performanceKeywordsResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Performance Keywords for ASIN: "
                                        + item.ASIN + " and Date: " + dateToParse + ". StatusCode: "
                                        + performanceKeywordsResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(performanceKeywordsResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + performanceKeywordsResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var performanceKeywordsData = JsonConvert.DeserializeObject<PerformanceKeywordsResponse>(performanceKeywordsResponse.Content);

                if (performanceKeywordsData != null && performanceKeywordsData.Total > 0)
                {
                    performanceKeywordsData.Data.ForEach(performanceKeyword =>
                    {
                        var performanceKeywordToInsert = new PerformanceKeyword()
                        {
                            asin = item.ASIN,
                            date = performanceKeyword.LastDate,
                            type = performanceKeyword.SponsoredTypeText,
                            campaign = performanceKeyword.CampaignName,
                            ad_group = performanceKeyword.AdGroupName,
                            keyword = performanceKeyword.Keyword,
                            state = performanceKeyword.State,
                            match = performanceKeyword.MatchType,
                            impressions = performanceKeyword.Impressions,
                            clicks = performanceKeyword.Clicks,
                            orders = performanceKeyword.Orders,
                            units = performanceKeyword.Units,
                            sales = performanceKeyword.Sales,
                            conversion = performanceKeyword.Conversion != null ? performanceKeyword.Conversion * 100 : null,
                            spend = performanceKeyword.Spent,
                            cost_per_click = performanceKeyword.CostPerClick,
                            click_through_rate = performanceKeyword.ClickThroughRate != null ? performanceKeyword.ClickThroughRate * 100 : null,
                            acos = performanceKeyword.ACOS != null ? performanceKeyword.ACOS * 100 : null,
                            roas = performanceKeyword.ROAS,
                            profit = performanceKeyword.Profit,
                            current_bid = performanceKeyword.CurrentBid,
                            break_even_bid = performanceKeyword.BreakEvenBid,
                            store_id = storeId
                        };
                        performanceKeywordsToInsert.Add(performanceKeywordToInsert);
                    });
                }

                performanceKeywordStartDate = performanceKeywordStartDate.AddDays(1);
            }

            return performanceKeywordsToInsert;
        }

        private static IRestResponse GetPerformanceKeywords(string cookieString, string asin, string startDate, string endDate)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/Performance/Keywords?countryCode=US&asinList=" + asin + "&from=" + startDate + "&to=" + endDate + "&handler=PerformanceKeywords&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
