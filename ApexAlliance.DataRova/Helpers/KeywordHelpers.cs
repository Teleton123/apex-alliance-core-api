using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.DataRova.Helpers
{
    public static class KeywordHelpers
    {
        public static List<DataRovaKeywordDbModel> GetAndPrepareKeywordsForInsert(string token, List<int> projectIds)
        {
            var keywordsToInsert = new List<DataRovaKeywordDbModel>();
            projectIds.ForEach((projectId) =>
            {
                var response = GetKeywords(token, projectId);
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting DataRova Keywords for ProjectId: " + projectId.ToString() + ". StatusCode: "
                                        + response.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + response.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var keywordsResponse = JsonConvert.DeserializeObject<DataRovaKeywordsResponse>(response.Content);
                if (keywordsResponse.status == "OK")
                {
                    var latestWeekData = keywordsResponse.data.latestWeek;
                    keywordsToInsert.AddRange(keywordsResponse.data.keywords.Select(item => new DataRovaKeywordDbModel()
                    {
                        project_id = projectId,
                        latest_week_date = latestWeekData != null ? latestWeekData.date : null,
                        asinsInTop10 = item.asinsInTop10,
                        clicks = item.clicks,
                        conv_rate = item.conv_rate,
                        daily_giveaway = item.daily_giveaway,
                        four_week = item.four_week,
                        keyword = item.keyword,
                        organic_rank = item.organic_rank,
                        sales = item.sales,
                        sales_dist = item.sales_dist,
                        sponsored_rank = item.sponsored_rank,
                        top_asin = item.top_asin,
                        top_asin_conv_rate = item.top_asin_conv_rate,
                        top_asin_weekly_clicks = item.top_asin_weekly_clicks,
                        top_asin_weekly_sales = item.top_asin_weekly_sales
                    }));
                }
            });

            return keywordsToInsert;
        }

        private static IRestResponse GetKeywords(string token, int projectId)
        {
            var client = new RestClient("https://api2.datarova.com/projects/keywords/" + projectId.ToString());
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", token);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
