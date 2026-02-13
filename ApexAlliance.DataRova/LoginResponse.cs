namespace ApexAlliance.DataRova
{
    public class LoginResponse
    {
        public LoginResponseAuthenticationResult AuthenticationResult { get; set; }
    }

    public class LoginResponseAuthenticationResult
    {
        public string AccessToken { get; set; }
        public int ExpiresIn { get; set; }
        public string IdToken { get; set; }
        public string RefreshToken { get; set; }
        public string TokenType { get; set; }
    }
}
