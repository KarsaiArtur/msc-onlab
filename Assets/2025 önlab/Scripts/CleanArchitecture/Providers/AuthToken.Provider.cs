using UnityEngine;

public class AuthTokenProvider : IAuthTokenProvider
{
    private const string TokenKey = "authenticationToken";
    private string _token;

    public AuthTokenProvider()
    {
        _token = PlayerPrefs.GetString(TokenKey, null);
    }

    public string GetToken() => _token;

    public void SetToken(string token)
    {
        _token = token;

        if (string.IsNullOrEmpty(token))
            PlayerPrefs.DeleteKey(TokenKey);
        else
            PlayerPrefs.SetString(TokenKey, token);
    }

    public void ClearToken()
    {
        _token = null;
        PlayerPrefs.DeleteKey(TokenKey);
    }
}