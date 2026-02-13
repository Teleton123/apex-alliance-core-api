using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class PlacementHelpers
    {
        public static List<Placement> PreparePlacementsForInsert(ScaleInsightsDb db, ParseAndSaveScaleInsightsDataModelItem item, string cookieString, int storeId)
        {
            var placementsToInsert = new List<Placement>();
            new Placement(db).DeleteDataForLastSevenDays(item.ASIN, storeId);
            var placementLastDateString = new PlacementQuery(db).GetLastDateByAsin(item.ASIN, storeId);

            var placementStartDate = DateTime.Parse(item.StartDate);
            if (placementLastDateString != null)
            {
                placementStartDate = DateTime.Parse(placementLastDateString).AddDays(1);
            }
            var placementEndDate = DateTime.Now.AddDays(-1);

            while (placementStartDate <= placementEndDate)
            {
                var dateToParse = placementStartDate.ToString("yyyy-MM-dd");

                var placementsResponse = GetPlacements(cookieString, item.ASIN, dateToParse);
                if (placementsResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Placements for ASIN: " + item.ASIN +
                                        " and Date: " + dateToParse + ". StatusCode: " +
                                        placementsResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(placementsResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + placementsResponse.ErrorMessage;
                    }

                    throw new Exception(errorMessage);
                }

                var placementsData = JsonConvert.DeserializeObject<PlacementsResponse>(placementsResponse.Content);

                if (placementsData != null && placementsData.Total > 0)
                {
                    placementsData.Data.ForEach((placement) =>
                    {
                        var placementToInsert = new Placement()
                        {
                            asin = item.ASIN,
                            date = dateToParse,
                            campaign_id = placement.CampaignID != null ? placement.CampaignID.ToString() : null,
                            campaign_name = placement.CampaignName,
                            state = placement.State,
                            type = placement.Type,
                            placement_type = placement.PlacementType,
                            placement = placement.Placement,
                            impressions = placement.Impressions,
                            clicks = placement.Clicks,
                            sales = placement.Sales,
                            spent = placement.Spent,
                            orders = placement.Orders,
                            units = placement.Units,
                            acos = placement.ACOS != null ? placement.ACOS * 100 : null,
                            conversion = placement.Conversion != null ? placement.Conversion * 100 : null,
                            cost_per_click = placement.CostPerClick,
                            click_through_rate = placement.ClickThroughRate != null ? placement.ClickThroughRate * 100 : null,
                            roas = placement.ROAS,
                            store_id = storeId
                        };
                        placementsToInsert.Add(placementToInsert);
                    });
                }

                placementStartDate = placementStartDate.AddDays(1);
            }

            return placementsToInsert;
        }

        private static IRestResponse GetPlacements(string cookieString, string asin, string date)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/Performance/Placements?countryCode=US&asinList=" + asin + "&from=" + date + "&to=" + date
                                        + "&handler=PerformanceCampaignPlacements&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
