using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.Intellivy.Helpers
{
    public static class CampaignHelpers
    {
        public static List<Campaign> PrepareCampaignsForInsert(ReferenceDb db, string bearerToken, int storeId)
        {
            var campaignsToInsert = new List<Campaign>();
            new Campaign(db).DeleteAllData();

            var campaignsResponse = GetCampaigns(bearerToken);
            if (campaignsResponse.StatusCode != System.Net.HttpStatusCode.OK)
            {
                var errorMessage = "Error while getting Intellivy Campaigns. StatusCode: "
                                    + campaignsResponse.StatusCode.ToString() + ".";
                if (!string.IsNullOrEmpty(campaignsResponse.ErrorMessage))
                {
                    errorMessage += " ErrorMessage: " + campaignsResponse.ErrorMessage + ".";
                }
                throw new Exception(errorMessage);
            }

            var campaignsData = JsonConvert.DeserializeObject<CampaignsResponse>(campaignsResponse.Content);
            if (campaignsData != null && campaignsData.data != null && campaignsData.data.Count() > 0)
            {
                campaignsData.data.ForEach((item) =>
                {
                    campaignsToInsert.Add(new Campaign()
                    {
                        unique_id = string.Format("{0}-{1}-{2}", item.id.ToString(), storeId.ToString(), item.product_test?.product_asin),
                        store_id = storeId,
                        data_id = item.id,
                        data_name = item.name,
                        data_type = item.type,
                        data_type_name = item.type_name,
                        data_keywords = string.Join(",", item.keywords),
                        data_custom_link = item.custom_link,
                        data_custom_review_page = item.custom_review_page,
                        data_start_date = DateTime.Parse(item.start_date),
                        data_end_date = DateTime.Parse(item.end_date),
                        data_duration = item.duration,
                        data_total = item.total,
                        data_currency_code = item.currency_code,
                        data_price = item.price,
                        data_total_cashback_payed = item.total_cashback_payed,
                        data_final_total = item.final_total,
                        data_lifecycle = item.lifecycle,
                        data_product_test_id = item.product_test?.id,
                        data_product_test_marketplace = item.product_test?.marketplace,
                        data_product_test_country = item.product_test?.country,
                        data_product_test_product_asin = item.product_test?.product_asin,
                        data_product_test_product_title = item.product_test?.product_title,
                        data_product_test_link = item.product_test?.link,
                        data_url_rotator_id = item.url_rotator_id,
                        data_url_rotator = item.url_rotator?.name,
                        data_url_rotator_review = item.url_rotator_review,
                        data_invoice_url = item.invoice_url,
                        data_questionnaires_count = item.questionnaires_count,
                        data_claim_count = item.claim_count
                    });
                });
            }

            return campaignsToInsert;
        }

        private static IRestResponse GetCampaigns(string bearerToken)
        {
            var client = new RestClient("https://app.intellivy.net/api/campaign/data?query=&limit=&ascending=1&page=&byColumn=0");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", bearerToken);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
