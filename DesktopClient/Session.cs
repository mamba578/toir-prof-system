using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace DesktopClient;

public static class Session
{
    public static HttpClient Client {get;} = new()
    {
        BaseAddress = new Uri("http://localhost:5018/")
    };

    public static string Token = "";
    public static string FullName = "";
    public static string Role = "";
    public static int? IdWork;

    public static void SetToken(string token)
    {
        Token = token;
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
