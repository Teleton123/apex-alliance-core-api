using ApexAlliance.Amazon.DeliveryTime;
using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKeyDeliveryTimeTool]
    [ApiController]
    [Route("api/[controller]")]
    public class AmazonDeliveryTimeController : ControllerBase
    {
        public ApiErrorsDb ApiErrorsDb { get; }

        public AmazonDeliveryTimeController(ApiErrorsDb apiErrorsDb)
        {
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("GetData")]
        [Obsolete]
        public async Task<string> GetData([FromBody] ADTPostModel data)
        {
            try
            {
                var results = GetDeliveryTimeData(data);
                return JsonSerializer.Serialize(results);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonDeliveryTimeController),
                    action_name = nameof(GetData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return e.Message;
            }
        }

        [Obsolete]
        private List<ADTResponseModel> GetDeliveryTimeData(ADTPostModel data)
        {
            List<ADTResponseModel> results = new List<ADTResponseModel>();

            var addressChangeClient = new RestClient("https://www.amazon.com/gp/delivery/ajax/address-change.html");
            addressChangeClient.Timeout = -1;
            var addressChangeRequest = new RestRequest(Method.POST);
            addressChangeRequest.AddHeader("Cookie", data.Cookie);
            addressChangeRequest.AddHeader("anti-csrftoken-a2z", data.AntiCsrfToken);
            addressChangeRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            addressChangeRequest.AddParameter("locationType", "LOCATION_INPUT");
            addressChangeRequest.AddParameter("zipCode", data.ZipCode);
            addressChangeRequest.AddParameter("deviceType", "web");
            addressChangeRequest.AddParameter("pageType", "Detail");
            addressChangeRequest.AddParameter("actionSource", "glow");
            addressChangeRequest.AddParameter("almBrandId", "");
            IRestResponse response = addressChangeClient.Execute(addressChangeRequest);

            foreach (var asin in data.ASINs)
            {
                bool retry = true;
                while (retry)
                {
                    var asin2Client = new RestClient("https://www.amazon.com/dp/" + asin);
                    asin2Client.Timeout = -1;
                    var asin2Request = new RestRequest(Method.GET);
                    asin2Request.AddHeader("Cookie", data.Cookie);
                    IRestResponse asin2Response = asin2Client.Execute(asin2Request);

                    if (asin2Response.StatusCode == System.Net.HttpStatusCode.OK || asin2Response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        if (asin2Response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            results.Add(new ADTResponseModel { ASIN = asin, ZipCode = data.ZipCode, DeliveryTime = "Not found" });
                        }
                        else
                        {
                            HtmlDocument htmlSnippet = new HtmlDocument();
                            htmlSnippet.LoadHtml(asin2Response.Content);

                            string result = "";

                            if (htmlSnippet.DocumentNode.SelectNodes("//span[@data-csa-c-content-id]") != null)
                            {
                                var spanNodes = htmlSnippet.DocumentNode.SelectNodes("//span[@data-csa-c-content-id]");

                                var cxpdm = spanNodes.FirstOrDefault(x => x.Attributes.FirstOrDefault(y => y.Value == "DEXUnifiedCXPDM") != null);
                                if (cxpdm != null)
                                {
                                    var node = cxpdm.ChildNodes.FirstOrDefault(x => x.Attributes.FirstOrDefault(y => y.Name == "class" && y.Value == "a-text-bold") != null);
                                    if (node != null)
                                    {
                                        result = node.InnerText;
                                    }
                                }

                                var cxsdm = spanNodes.FirstOrDefault(x => x.Attributes.FirstOrDefault(y => y.Value == "DEXUnifiedCXSDM") != null);
                                if (cxsdm != null)
                                {
                                    var node = cxsdm.ChildNodes.FirstOrDefault(x => x.Attributes.FirstOrDefault(y => y.Name == "class" && y.Value == "a-text-bold") != null);
                                    if (node != null)
                                    {
                                        result = node.InnerText;
                                    }
                                }
                            }

                            results.Add(new ADTResponseModel { ASIN = asin, ZipCode = data.ZipCode, DeliveryTime = result });
                        }
                        retry = false;
                    }
                    else
                    {
                        Thread.Sleep(5000);
                    }
                }
            }

            return results;
        }
    }
}
