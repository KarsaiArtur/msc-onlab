public interface IAuthTokenProvider
{
    string GetToken();
    void SetToken(string token);
    void ClearToken();
}