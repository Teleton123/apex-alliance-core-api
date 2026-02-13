using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class CampaignHelpers
    {
        public static List<Campaign> PrepareCampaignsForInsert(ScaleInsightsDb db, ParseAndSaveScaleInsightsDataModelItem item, string cookieString, int storeId)
        {
            var campaignsToInsert = new List<Campaign>();
            new Campaign(db).DeleteDataForLastSevenDays(item.ASIN, storeId);
            var campaignLastDateString = new CampaignQuery(db).GetLastDateByAsin(item.ASIN, storeId);

            var campaignStartDate = DateTime.Parse(item.StartDate);
            if (campaignLastDateString != null)
            {
                campaignStartDate = DateTime.Parse(campaignLastDateString).AddDays(1);
            }
            var campaignEndDate = DateTime.Now.AddDays(-1);

            while (campaignStartDate <= campaignEndDate)
            {
                var dateToParse = campaignStartDate.ToString("yyyy-MM-dd");

                var campaignsResponse = GetCampaigns(cookieString, item.ASIN, dateToParse, dateToParse);
                if (campaignsResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "Error while getting Campaigns for ASIN: "
                                        + item.ASIN + " and Date: " + dateToParse + ". StatusCode: "
                                        + campaignsResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(campaignsResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + campaignsResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var campaignsData = JsonConvert.DeserializeObject<CampaignsResponse>(campaignsResponse.Content);

                if (campaignsData != null && campaignsData.Total > 0)
                {
                    campaignsData.Data.ForEach(campaign =>
                    {
                        var campaignToInsert = new Campaign()
                        {
                            asin = item.ASIN,
                            date = dateToParse,
                            acos = campaign.ACOS != null ? campaign.ACOS * 100 : null,
                            budget = campaign.Budget,
                            campaign_id = campaign.CampaignId.HasValue ? campaign.CampaignId.ToString() : null,
                            campaign_name = campaign.CampaignName,
                            click_through_rate = campaign.ClickThroughRate != null ? campaign.ClickThroughRate * 100 : null,
                            clicks = campaign.Clicks,
                            conversion = campaign.Conversion != null ? campaign.Conversion * 100 : null,
                            cost_per_click = campaign.CostPerClick,
                            impressions = campaign.Impressions,
                            orders = campaign.Orders,
                            roas = campaign.ROAS,
                            sales = campaign.Sales,
                            spent = campaign.Spent,
                            sponsored_type = campaign.SponsoredType,
                            sponsored_type_text = campaign.SponsoredTypeText,
                            state = campaign.State,
                            type = campaign.Type,
                            units = campaign.Units,
                            store_id = storeId
                        };
                        campaignsToInsert.Add(campaignToInsert);
                    });
                }

                campaignStartDate = campaignStartDate.AddDays(1);
            }

            return campaignsToInsert;
        }

        private static IRestResponse GetCampaigns(string cookieString, string asin, string startDate, string endDate)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Ads/Performance/Campaigns?countryCode=US&asinList=" + asin + "&from=" + startDate + "&to=" + endDate + "&handler=PerformanceCampaigns&sort=&group=&filter=");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", cookieString);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
