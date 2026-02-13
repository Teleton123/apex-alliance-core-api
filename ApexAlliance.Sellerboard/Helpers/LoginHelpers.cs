using RestSharp;
using System.Linq;

namespace ApexAlliance.Sellerboard.Helpers
{
    public static class LoginHelpers
    {
        public static string Login(string username, string password, string accountId)
        {
            var client = new RestClient("https://app.sellerboard.com/en/auth/login/");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse getLoginResponse = client.Execute(request);
            var name = getLoginResponse.Content.Split("class=\"btn btn-primary btn-lg\">Continue</button>")[1].Split("<input type=\"hidden\" name=\"redirect\" value=\"\"/>")[0].Split("<input type=\"hidden\" name=\"")[1].Split("\" value=\"")[0];
            var value = getLoginResponse.Content.Split("class=\"btn btn-primary btn-lg\">Continue</button>")[1].Split("<input type=\"hidden\" name=\"redirect\" value=\"\"/>")[0].Split("\" value=\"")[1].Split("\"/>\n")[0];
            string cookie = "";
            var setCookie = getLoginResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
            if (setCookie != null)
            {
                cookie = setCookie.Value.ToString();
            }
            PostLoginPage(name, value, cookie, username, password, accountId);
            return cookie;
        }

        public static void PostLoginPage(string name, string value, string cookie, string username, string password, string accountId)
        {
            var client = new RestClient("https://app.sellerboard.com/en/auth/login/");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Cookie", cookie);
            request.AddParameter("login", username);
            request.AddParameter("password", password);
            request.AddParameter(name, value);
            request.AddParameter("redirect", "");
            request.AddParameter("selling_partner_id", "");
            request.AddParameter("amazon_callback_uri", "");
            request.AddParameter("amazon_state", "");
            IRestResponse response = client.Execute(request);

            SwitchAccount(cookie, accountId, name, value);
        }

        public static void SwitchAccount(string cookie, string accountId, string name, string value)
        {
            var client = new RestClient("https://app.sellerboard.com/en/setup/switchAccount");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Cookie", cookie);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("account", accountId);
            request.AddParameter(name, value);
            IRestResponse response = client.Execute(request);
        }
    }
}
