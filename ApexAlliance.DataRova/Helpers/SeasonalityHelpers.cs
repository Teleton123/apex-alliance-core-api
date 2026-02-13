using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.DataRova.Helpers
{
    public static class SeasonalityHelpers
    {
        public static List<DataRovaSeasonalityDbModel> GetAndPrepareSeasonalityDataForInsert(string token, List<int> projectIds)
        {
            var seasonalityDataToInsert = new List<DataRovaSeasonalityDbModel>();
            projectIds.ForEach((projectId) =>
            {
                var response = GetSeasonalityData(token, projectId);
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting DataRova Seasonality data for ProjectId: " + projectId.ToString() + ". StatusCode: "
                                        + response.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + response.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var seasonalityDataResponse = JsonConvert.DeserializeObject<DataRovaSeasonalityResponse>(response.Content);
                if (seasonalityDataResponse.status == "OK")
                {
                    seasonalityDataToInsert.AddRange(seasonalityDataResponse.data.Select(item => new DataRovaSeasonalityDbModel()
                    {
                        project_id = projectId,
                        week = item.week,
                        date0YearAgo = item.date0YearAgo,
                        date1YearAgo = item.date1YearAgo,
                        date2YearAgo = item.date2YearAgo,
                        date3YearAgo = item.date3YearAgo,
                        date4YearAgo = item.date4YearAgo,
                        marketplace = item.marketplace,
                        sales0 = item.sales0,
                        sales1 = item.sales1,
                        sales2 = item.sales2,
                        sales3 = item.sales3,
                        sales4 = item.sales4,
                        clicks0 = item.clicks0,
                        clicks1 = item.clicks1,
                        clicks2 = item.clicks2,
                        clicks3 = item.clicks3,
                        clicks4 = item.clicks4,
                        conv_rate0 = item.conv_rate0,
                        conv_rate1 = item.conv_rate1,
                        conv_rate2 = item.conv_rate2,
                        conv_rate3 = item.conv_rate3,
                        conv_rate4 = item.conv_rate4
                    }));
                }
            });

            return seasonalityDataToInsert;
        }

        private static IRestResponse GetSeasonalityData(string token, int projectId)
        {
            var client = new RestClient("https://api2.datarova.com/projects/seasonality/" + projectId.ToString() + "?rangeType=weekly");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", token);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
