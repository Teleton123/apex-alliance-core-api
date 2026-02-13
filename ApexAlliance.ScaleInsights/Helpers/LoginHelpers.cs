using RestSharp;

namespace ApexAlliance.ScaleInsights.Helpers
{
    public static class LoginHelpers
    {
        public static IRestResponse GetLoginPage()
        {
            var client = new RestClient("https://portal.scaleinsights.com/Identity/Account/Login");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            return response;
        }

        public static IRestResponse PostLoginPage(string userName, string password, string requestVerificationToken, string cookie)
        {
            var client = new RestClient("https://portal.scaleinsights.com/Identity/Account/Login");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Cookie", cookie);
            request.AddParameter("Input.UserName", userName);
            request.AddParameter("Input.Password", password);
            request.AddParameter("Input.RememberMe", "false");
            request.AddParameter("__RequestVerificationToken", requestVerificationToken);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
