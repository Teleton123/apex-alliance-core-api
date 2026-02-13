using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class SearchTermDetailHelpers
    {
        public static List<SearchTermDetail> PrepareSearchTermDetailsForInsert(string cookieString, int store_id, List<List<string>> dataToPrepare)
        {
            var searchTermDetailsToInsert = new List<SearchTermDetail>();

            dataToPrepare.ForEach((item) =>
            {
                var searchTerm = item[0];
                var asin = item[1];
                var date = item[2];
                var searchTermDetailsResponse = GetSearchTermDetails(cookieString, searchTerm, asin, date);

                if (!searchTermDetailsResponse.Content.StartsWith("<!DOCTYPE html>"))
                {
                    var searchTermDetailsData = JsonConvert.DeserializeObject<SearchTermDetailsResponse>(searchTermDetailsResponse.Content);
                    if (searchTermDetailsData != null && searchTermDetailsData.Total > 0)
                    {
                        searchTermDetailsData.Data.ForEach((searchTermDetailData) =>
                        {
                            string searchTermToInsert = null;
                            if (searchTerm != null)
                            {
                                searchTermToInsert = Regex.Replace(searchTerm.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "");
                                if (searchTermToInsert.EndsWith("\\"))
                                {
                                    searchTermToInsert += @"\";
                                }
                            }

                            var searchTermDetail = new SearchTermDetail()
                            {
                                acos = searchTermDetailData.ACOS != null ? searchTermDetailData.ACOS * 100 : null,
                                conversion = searchTermDetailData.Conversion != null ? searchTermDetailData.Conversion * 100 : null,
                                ad_group_id = searchTermDetailData.AdGroupId,
                                ad_group_name = searchTermDetailData.AdGroupName,
                                asin = asin,
                                campaign_id = searchTermDetailData.CampaignId,
                                campaign_name = searchTermDetailData.CampaignName,
                                clicks = searchTermDetailData.Clicks,
                                cost = searchTermDetailData.Cost,
                                cost_per_click = searchTermDetailData.CostPerClick,
                                current_bid = searchTermDetailData.CurrentBid,
                                date = date,
                                keyword = searchTermDetailData.Keyword,
                                keyword_id = searchTermDetailData.KeywordId,
                                last_date = searchTermDetailData.LastDate,
                                match_type = searchTermDetailData.MatchType,
                                orders = searchTermDetailData.Orders,
                                roas = searchTermDetailData.ROAS,
                                sales = searchTermDetailData.Sales,
                                search_term = searchTermToInsert,
                                state = searchTermDetailData.State,
                                units = searchTermDetailData.Units,
                                store_id = store_id
                            };
                            searchTermDetailsToInsert.Add(searchTermDetail);
                        });
                    }
                }
            });

            return searchTermDetailsToInsert;
        }
        private static IRestResponse GetSearchTermDetails(string cookieString, string searchTerm, string asin, string date)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/SearchTerms?countryCode=US&searchTerm=" + searchTerm
                + "&asin=" + asin + "&from=" + date + "&to=" + date + "&handler=SponsoredProductKeywords&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }

        public static async Task<List<SearchTermDetail>> PrepareSearchTermDetailsForInsertAsync(string cookieString, int store_id, List<List<string>> dataToPrepare)
        {
            var searchTermDetailsToInsert = new List<SearchTermDetail>();

            var tasks = dataToPrepare.Select(x => GetSearchTermDetailsAsync(searchTermDetailsToInsert, cookieString, x[0], x[1], x[2], store_id));

            await Task.WhenAll(tasks);

            return searchTermDetailsToInsert;
        }

        private static async Task GetSearchTermDetailsAsync(List<SearchTermDetail> list, string cookieString, string searchTerm, string asin, string date, int storeId)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/SearchTerms?countryCode=US&searchTerm=" + searchTerm
                + "&asin=" + asin + "&from=" + date + "&to=" + date + "&handler=SponsoredProductKeywords&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = await client.ExecuteAsync(request);

            if (!response.Content.StartsWith("<!DOCTYPE html>"))
            {
                var searchTermDetailsData = JsonConvert.DeserializeObject<SearchTermDetailsResponse>(response.Content);
                if (searchTermDetailsData != null && searchTermDetailsData.Total > 0)
                {
                    searchTermDetailsData.Data.ForEach((searchTermDetailData) =>
                    {
                        string searchTermToInsert = null;
                        if (searchTerm != null)
                        {
                            searchTermToInsert = Regex.Replace(searchTerm.Replace("'", @"\'"), @"[^\u0000-\u007F]+", "");
                            if (searchTermToInsert.EndsWith("\\"))
                            {
                                searchTermToInsert += @"\";
                            }
                        }

                        var searchTermDetail = new SearchTermDetail()
                        {
                            acos = searchTermDetailData.ACOS != null ? searchTermDetailData.ACOS * 100 : null,
                            conversion = searchTermDetailData.Conversion != null ? searchTermDetailData.Conversion * 100 : null,
                            ad_group_id = searchTermDetailData.AdGroupId,
                            ad_group_name = searchTermDetailData.AdGroupName,
                            asin = asin,
                            campaign_id = searchTermDetailData.CampaignId,
                            campaign_name = searchTermDetailData.CampaignName,
                            clicks = searchTermDetailData.Clicks,
                            cost = searchTermDetailData.Cost,
                            cost_per_click = searchTermDetailData.CostPerClick,
                            current_bid = searchTermDetailData.CurrentBid,
                            date = date,
                            keyword = searchTermDetailData.Keyword,
                            keyword_id = searchTermDetailData.KeywordId,
                            last_date = searchTermDetailData.LastDate,
                            match_type = searchTermDetailData.MatchType,
                            orders = searchTermDetailData.Orders,
                            roas = searchTermDetailData.ROAS,
                            sales = searchTermDetailData.Sales,
                            search_term = searchTermToInsert,
                            state = searchTermDetailData.State,
                            units = searchTermDetailData.Units,
                            store_id = storeId
                        };
                        list.Add(searchTermDetail);
                    });
                }
            }
        }
    }
}
