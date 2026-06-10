using System.Net.Http;

class HttpHelper
{
    private static HttpClient client = new HttpClient()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public static async Task<int> GetStatusCode(string url)
    {
        for (int i = 0; i < 3; i++)
        {
            try
            {
                var response = await client.GetAsync(url);
                return (int)response.StatusCode;
            }
            catch
            {
                await Task.Delay(1000);
            }
        }

        return -1;
    }

    public static async Task<string> GetXml(string url)
    {
        try
        {
            var response = await client.GetStringAsync(url);
            return response;
        }
        catch
        {
            return null;
        }
    }
}