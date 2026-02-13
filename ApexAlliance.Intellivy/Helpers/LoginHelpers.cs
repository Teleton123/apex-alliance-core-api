using Newtonsoft.Json;
using RestSharp;
using System.Linq;

namespace ApexAlliance.Intellivy.Helpers
{
    public static class LoginHelpers
    {
        public static string Login(string username, string password)
        {
            var getLoginPageResponse = GetLoginPage();
            if(getLoginPageResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var postLoginPageResponse = PostLoginPage(username, password);
                if(postLoginPageResponse.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var loginResponse = JsonConvert.DeserializeObject<LoginPostResponse>(postLoginPageResponse.Content);
                    var bearerToken = "Bearer " + loginResponse.token;
                    return bearerToken;
                }
            }

            return null;
        }

        public static IRestResponse GetLoginPage()
        {
            var client = new RestClient("https://intellivy.net/login");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            return response;
        }

        public static IRestResponse PostLoginPage(string userName, string password)
        {
            var client = new RestClient("https://app.intellivy.net/api/auth/login");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("email", userName);
            request.AddParameter("password", password);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
