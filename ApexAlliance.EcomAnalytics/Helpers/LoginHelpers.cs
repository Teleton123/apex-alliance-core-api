using Newtonsoft.Json;
using RestSharp;

namespace ApexAlliance.EcomAnalytics.Helpers
{
    public static class LoginHelpers
    {
        public static string LoginAndGetToken(string username, string password)
        {
            var client = new RestClient("https://cognito-idp.us-west-2.amazonaws.com/");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("x-amz-target", "AWSCognitoIdentityProviderService.InitiateAuth");
            request.AddHeader("x-amz-user-agent", "aws-amplify/0.1.x js");
            request.AddHeader("content-type", "application/x-amz-json-1.1");
            var body = @"{""AuthFlow"":""USER_PASSWORD_AUTH"",""ClientId"":""5dcti49pggi19uqs3df8iae3o1"",""AuthParameters"":{""USERNAME"":""" + username + @""",""PASSWORD"":""" + password + @"""},""ClientMetadata"":{}}";
            request.AddParameter("application/x-amz-json-1.1", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(response.Content);
            return loginResponse.AuthenticationResult.AccessToken;
        }
    }
}
