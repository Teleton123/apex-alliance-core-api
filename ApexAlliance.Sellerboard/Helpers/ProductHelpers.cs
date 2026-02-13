using Newtonsoft.Json;
using RestSharp;
using System.Linq;

namespace ApexAlliance.Sellerboard.Helpers
{
    public static class ProductHelpers
    {
        public static string GetProductIdByAsin(string asin, string cookie)
        {
            var client = new RestClient("https://app.sellerboard.com/en/products/search");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Cookie", cookie);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("term", asin);
            IRestResponse response = client.Execute(request);
            var data = JsonConvert.DeserializeObject<ProductSearchResponse>(response.Content);
            if(data != null && data.results != null && data.results.Count() > 0)
            {
                return data.results.First().ProductID;
            }
            else
            {
                return null;
            }
        }
    }
}
