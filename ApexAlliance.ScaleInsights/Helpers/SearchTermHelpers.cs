using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class SearchTermHelpers
    {
        public static List<SearchTerm> PrepareSearchTermsForInsert(ScaleInsightsDb db, ParseAndSaveScaleInsightsDataModelItem item, string cookieString, int storeId)
        {
            var searchTermsToInsert = new List<SearchTerm>();
            new SearchTerm(db).DeleteDataForLastSevenDays(item.ASIN, storeId);
            var searchTermLastDateString = new SearchTermQuery(db).GetLastDateByAsin(item.ASIN, storeId);

            var searchTermStartDate = DateTime.Parse(item.StartDate);
            if (searchTermLastDateString != null)
            {
                searchTermStartDate = DateTime.Parse(searchTermLastDateString).AddDays(1);
            }
            var searchTermEndDate = DateTime.Now.AddDays(-1);

            while (searchTermStartDate <= searchTermEndDate)
            {
                var dateToParse = searchTermStartDate.ToString("yyyy-MM-dd");

                var searchTermsResponse = GetSearchTerms(cookieString, item.ASIN, dateToParse);
                if (searchTermsResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Search Terms for ASIN: " + item.ASIN
                                        + " and Date: " + dateToParse + ". StatusCode: "
                                        + searchTermsResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(searchTermsResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + searchTermsResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var searchTermsData = JsonConvert.DeserializeObject<SearchTermsResponse>(searchTermsResponse.Content);

                if (searchTermsData != null && searchTermsData.Total > 0)
                {
                    searchTermsData.Data.ForEach((searchTerm) =>
                    {
                        var searchTermToInsert = new SearchTerm()
                        {
                            acos = searchTerm.ACOS != null ? searchTerm.ACOS * 100 : null,
                            asin = item.ASIN,
                            break_even_bid = searchTerm.BreakEvenBid,
                            clicks = searchTerm.Clicks,
                            click_through_rate = searchTerm.ClickThroughRate != null ? searchTerm.ClickThroughRate * 100 : null,
                            conversion = searchTerm.Conversion != null ? searchTerm.Conversion * 100 : null,
                            cost_per_click = searchTerm.CostPerClick,
                            cost_per_order = searchTerm.CostPerOrder,
                            date = dateToParse,
                            impressions = searchTerm.Impressions,
                            orders = searchTerm.Orders,
                            profit = searchTerm.Profit,
                            roas = searchTerm.ROAS,
                            sales = searchTerm.Sales,
                            search_term = searchTerm.SearchTerm,
                            spend = searchTerm.Spent,
                            sponsored = searchTerm.SponsoredTypeText,
                            units = searchTerm.Units,
                            store_id = storeId
                        };
                        searchTermsToInsert.Add(searchTermToInsert);
                    });
                }

                searchTermStartDate = searchTermStartDate.AddDays(1);
            }

            return searchTermsToInsert;
        }

        private static IRestResponse GetSearchTerms(string cookieString, string asin, string date)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/SearchTerms?countryCode=US&asin=" + asin
                + "&from=" + date + "&to=" + date + "&handler=ProductSearchTermStats&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
