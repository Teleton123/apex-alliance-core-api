using ApexAlliance.DBs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.Intellivy.Helpers
{
    public static class OrderAndWalletHelpers
    {
        public static List<Order> PrepareOrdersForInsert(ReferenceDb db, string bearerToken, List<int?> campaingIds)
        {
            var ordersToInsert = new List<Order>();
            new Order(db).DeleteAllData();

            int index = 0;
            campaingIds.ForEach((campaignId) =>
            {
                if (campaignId.HasValue)
                {
                    var ordersResponse = GetOrders(campaignId.ToString(), bearerToken);
                    if (ordersResponse.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        var errorMessage = "Error while getting Intellivy Orders for CampaignId: " + campaignId.ToString() + ". StatusCode: "
                                            + ordersResponse.StatusCode.ToString() + ".";
                        if (!string.IsNullOrEmpty(ordersResponse.ErrorMessage))
                        {
                            errorMessage += " ErrorMessage: " + ordersResponse.ErrorMessage + ".";
                        }
                        throw new Exception(errorMessage);
                    }

                    var ordersData = JsonConvert.DeserializeObject<OrdersResponse>(ordersResponse.Content);
                    if (ordersData != null && ordersData.data != null && ordersData.data.Count() > 0)
                    {
                        ordersData.data.ForEach((item) =>
                        {
                            ordersToInsert.Add(new Order()
                            {
                                campaign_id = item.id.ToString(),
                                order_id = item.orderId,
                                created_at = item.created_at
                            });
                        });
                    }
                }

                index++;
            });

            return ordersToInsert;
        }

        public static List<Wallet> PrepareWalletsForInsert(ReferenceDb db, string bearerToken, List<int?> campaingIds, int storeId)
        {
            var walletsToInsert = new List<Wallet>();
            new Wallet(db).DeleteAllData();

            var client = new RestClient("https://app.intellivy.net/");
            campaingIds.ForEach((campaignId) =>
            {
                if (campaignId.HasValue)
                {
                    var request = new RestRequest("api/wallet/transactions?currency=USD&query=" + campaignId + "&limit=100&ascending=1&page=1&byColumn=0", Method.GET);
                    request.AddHeader("Authorization", bearerToken);
                    IRestResponse response = client.Execute(request);

                    if(response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var walletsData = JsonConvert.DeserializeObject<WalletsResponse>(response.Content);
                        if (walletsData != null && walletsData.data != null && walletsData.data.Count() > 0)
                        {
                            var data = walletsData.data.Select(item => new Wallet()
                            {
                                in_id = item.id,
                                store_id = storeId,
                                balance = !string.IsNullOrEmpty(item.balance) ? decimal.Parse(item.balance) : (decimal?)null,
                                created_at = item.created_at,
                                currency_code = item.currency_code,
                                description = item.description,
                                mutation = !string.IsNullOrEmpty(item.mutation) ? decimal.Parse(item.mutation) : (decimal?)null,
                                remarks = item.remarks,
                                model_id = item.model_id,
                                model_type = item.model_type,
                                invoice_id = item.invoice?.id,
                                invoice_subject_id = item.invoice?.subject_id,
                                invoice_subject_type = item.invoice?.subject_type,
                                invoice_title = item.invoice?.title,
                                invoice_url = item.invoice?.url,
                                model_invoice_id = item.model?.invoice?.id,
                                model_invoice_subject_id = item.model?.invoice?.subject_id,
                                model_invoice_subject_type = item.model?.invoice?.subject_type,
                                model_invoice_title = item.model?.invoice?.title,
                                model_invoice_url = item.model?.invoice?.url
                            });
                            walletsToInsert.AddRange(data);
                        }
                    }
                }
            });

            return walletsToInsert;
        }

        public static OrdersAndWalletsModel PrepareOrdersAndWalletsForInsert(ReferenceDb db, string bearerToken, List<int?> campaingIds, int storeId)
        {
            var ordersToInsert = new List<Order>();
            var walletsToInsert = new List<Wallet>();
            new Order(db).DeleteAllData();
            new Wallet(db).DeleteAllData();

            int index = 0;
            campaingIds.ForEach((campaignId) =>
            {
                if (campaignId.HasValue)
                {
                    var ordersResponse = GetOrders(campaignId.ToString(), bearerToken);
                    if (ordersResponse.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        var errorMessage = "Error while getting Intellivy Orders for CampaignId: " + campaignId.ToString() + ". StatusCode: "
                                            + ordersResponse.StatusCode.ToString() + ".";
                        if (!string.IsNullOrEmpty(ordersResponse.ErrorMessage))
                        {
                            errorMessage += " ErrorMessage: " + ordersResponse.ErrorMessage + ".";
                        }
                        throw new Exception(errorMessage);
                    }

                    var ordersData = JsonConvert.DeserializeObject<OrdersResponse>(ordersResponse.Content);
                    if (ordersData != null && ordersData.data != null && ordersData.data.Count() > 0)
                    {
                        ordersData.data.ForEach((item) =>
                        {
                            ordersToInsert.Add(new Order()
                            {
                                campaign_id = item.id.ToString(),
                                order_id = item.orderId,
                                created_at = item.created_at
                            });
                        });
                    }

                    var walletsResponse = GetWallets(campaignId.ToString(), bearerToken);
                    if (walletsResponse.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        var errorMessage = "Error while getting Intellivy Wallets for CampaignId: " + campaignId.ToString() + ". StatusCode: "
                                            + walletsResponse.StatusCode.ToString() + ".";
                        if (!string.IsNullOrEmpty(walletsResponse.ErrorMessage))
                        {
                            errorMessage += " ErrorMessage: " + walletsResponse.ErrorMessage + ".";
                        }
                        throw new Exception(errorMessage);
                    }

                    var walletsData = JsonConvert.DeserializeObject<WalletsResponse>(walletsResponse.Content);
                    if (walletsData != null && walletsData.data != null && walletsData.data.Count() > 0)
                    {
                        walletsData.data.ForEach((item) =>
                        {
                            walletsToInsert.Add(new Wallet()
                            {
                                in_id = item.id,
                                store_id = storeId,
                                balance = !string.IsNullOrEmpty(item.balance) ? decimal.Parse(item.balance) : (decimal?)null,
                                created_at = item.created_at,
                                currency_code = item.currency_code,
                                description = item.description,
                                mutation = !string.IsNullOrEmpty(item.mutation) ? decimal.Parse(item.mutation) : (decimal?)null,
                                remarks = item.remarks,
                                model_id = item.model_id,
                                model_type = item.model_type,
                                invoice_id = item.invoice?.id,
                                invoice_subject_id = item.invoice?.subject_id,
                                invoice_subject_type = item.invoice?.subject_type,
                                invoice_title = item.invoice?.title,
                                invoice_url = item.invoice?.url,
                                model_invoice_id = item.model?.invoice?.id,
                                model_invoice_subject_id = item.model?.invoice?.subject_id,
                                model_invoice_subject_type = item.model?.invoice?.subject_type,
                                model_invoice_title = item.model?.invoice?.title,
                                model_invoice_url = item.model?.invoice?.url
                            });
                        });
                    }
                }

                index++;
            });

            return new OrdersAndWalletsModel() { Orders = ordersToInsert, Wallets = walletsToInsert };
        }

        private static IRestResponse GetOrders(string campaignId, string bearerToken)
        {
            var client = new RestClient("https://app.intellivy.net/api/campaign/" + campaignId + "/validated-orders?query=&limit=100&ascending=1&page=1&byColumn=0");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", bearerToken);
            IRestResponse response = client.Execute(request);
            return response;
        }

        private static IRestResponse GetWallets(string campaignId, string bearerToken)
        {
            var client = new RestClient("https://app.intellivy.net/api/wallet/transactions?currency=USD&query=" + campaignId + "&limit=100&ascending=1&page=1&byColumn=0");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", bearerToken);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
