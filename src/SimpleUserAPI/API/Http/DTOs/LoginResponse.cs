namespace SimpleUserAPI.API.Http.DTOs
{
    public class LoginResponse
    {
        public string JwtToken { get; set; } = string.Empty;

        public LoginResponse(string jwt)
        {
            JwtToken = jwt;
        }
    }
}