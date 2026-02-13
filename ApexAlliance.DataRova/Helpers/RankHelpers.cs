using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.DataRova.Helpers
{
    public static class RankHelpers
    {
        public static List<DataRovaRankDbModel> GetAndPrepareRanksForInsert(string token, List<KeyValuePair<int, string>> values)
        {
            var ranksToInsert = new List<DataRovaRankDbModel>();

            values.ForEach((value) =>
            {
                int projectId = value.Key;
                string asin = value.Value;
                var response = GetRanks(token, projectId, asin);

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting DataRova Ranks for ProjectId: " + projectId.ToString() + " and ASIN: " + asin + ". StatusCode: "
                                        + response.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + response.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var ranksResponse = JsonConvert.DeserializeObject<DataRovaRanksResponse>(response.Content);
                if (ranksResponse.status == "OK")
                {
                    var dateRange = ranksResponse.data.dateRange;
                    var responseData = ranksResponse.data.responseData;
                    responseData.ForEach((responseItem) =>
                    {
                        var keyword = (string)responseItem["keyword"];
                        var asin = (string)responseItem["ASIN"];
                        var rankedAsin = (string)responseItem["rankedAsin"];
                        var salesvolumeString = (string)responseItem["salesvolume"];
                        var salesvolume = salesvolumeString != null ? int.Parse(salesvolumeString) : (int?)null;

                        for (int i = 0; i < dateRange.Count(); i++)
                        {
                            var date = dateRange[i];
                            long? organicRank = (long?)responseItem["organic_" + date];
                            long? sponsoredRank = (long?)responseItem["sponsored_" + date];
                            bool choiceBadge = (bool)responseItem["choice_badge_" + date];

                            ranksToInsert.Add(new DataRovaRankDbModel()
                            {
                                project_id = projectId,
                                date = date,
                                keyword = keyword,
                                asin = asin,
                                agg_organic_rank = organicRank,
                                agg_sponsored_rank = sponsoredRank,
                                agg_choice_badge = choiceBadge,
                                rankedAsin = rankedAsin,
                                salesvolume = salesvolume
                            });
                        }
                    });
                }
            });

            return ranksToInsert;
        }

        private static IRestResponse GetRanks(string token, int projectId, string asin)
        {
            var client = new RestClient("https://api2.datarova.com/projects/rank-tracker/" + projectId.ToString() + "?ASIN=" + asin);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", token);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
