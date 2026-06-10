using Microsoft.Extensions.Configuration;

class ConfigHelper
{
    public static List<string> GetSites()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        return config.GetSection("Sites").Get<List<string>>();
    }
}