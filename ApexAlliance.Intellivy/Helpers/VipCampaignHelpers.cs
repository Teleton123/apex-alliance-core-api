using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.Intellivy.Helpers
{
    public static class VipCampaignHelpers
    {
        public static List<VipCampaign> PrepareVipCampaignsForInsert(ReferenceDb db, string bearerToken, int storeId)
        {
            var vipCampaignsToInsert = new List<VipCampaign>();
            new VipCampaign(db).DeleteAllData();

            var vipCampaignsResponse = GetVipCampaigns(bearerToken);
            if (vipCampaignsResponse.StatusCode != System.Net.HttpStatusCode.OK)
            {
                var errorMessage = "Error while getting Intellivy VipCampaigns. StatusCode: "
                                    + vipCampaignsResponse.StatusCode.ToString() + ".";
                if (!string.IsNullOrEmpty(vipCampaignsResponse.ErrorMessage))
                {
                    errorMessage += " ErrorMessage: " + vipCampaignsResponse.ErrorMessage + ".";
                }
                throw new Exception(errorMessage);
            }

            var vipCampaignsData = JsonConvert.DeserializeObject<VipCampaignsReponse>(vipCampaignsResponse.Content);
            if (vipCampaignsData != null && vipCampaignsData.data != null && vipCampaignsData.data.Count() > 0)
            {
                vipCampaignsData.data.ForEach((item) =>
                {
                    vipCampaignsToInsert.Add(new VipCampaign()
                    {
                        campaign_end = item.campaign_end,
                        campaign_start = item.campaign_start,
                        campaign_type = item.campaign_type,
                        can_copy = item.can_copy,
                        copy_url = item.copy_url,
                        costs = item.costs,
                        currency_code = item.currency_code,
                        duration = item.duration,
                        edit_url = item.edit_url,
                        invoice_url = item.invoice_url,
                        in_id = item.id,
                        keywords = item.keywords,
                        keywords_fluff = item.keywords_fluff,
                        keywords_secondary = item.keywords_secondary,
                        lifecycle = item.lifecycle,
                        marketplace_id = item.marketplace_id,
                        name = item.name,
                        pause_url = item.pause_url,
                        product_asin = item.product_asin,
                        progress = item.progress,
                        store_id = storeId,
                        total = item.total
                    });
                });
            }

            return vipCampaignsToInsert;
        }

        private static IRestResponse GetVipCampaigns(string bearerToken)
        {
            var client = new RestClient("https://app.intellivy.net/api/ranking-vip-campaign?query=&limit=&ascending=1&page=1&byColumn=0");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", bearerToken);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
