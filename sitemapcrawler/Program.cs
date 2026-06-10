using sitemapcrawler.Helpers;
using System.ComponentModel;
using Microsoft.Extensions.Configuration;
using sitemapcrawler.DataAccess;
using sitemapcrawler.Services;
class program


{
    static List<string> errorList = new List<string>();
    static HashSet<string> visited = new HashSet<string>();
    static UrlLogDal dal;
    static MailService mail;

    static async Task Main(string[] args)
    {

        var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

        var sites = config.GetSection("Sites").Get<List<string>>();

        foreach (var site in sites)
        {

            Console.WriteLine($"\n========== {site} ==========");
            errorList.Clear();
            visited.Clear();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            await CrawlSitemap(site + "/sitemap.xml");
            sw.Stop();
            Console.WriteLine($"⏱ Süre: {sw.Elapsed:mm\\:ss}");
            if (errorList.Count > 0)
            {
                string body =
                    $"Site: {site}\n" +
                    $"Toplam Hata: {errorList.Count}\n" +
                    $"Süre: {sw.Elapsed.TotalSeconds} saniye\n\n" +
                    string.Join("\n", errorList);

                mail.Send(
                    $"{site} - Hatalı URL Raporu",
                    body
                );
            }
            else
            {
                Console.WriteLine("Hata bulunamadı");
            }
        }

        Console.WriteLine("\nTüm siteler işlendi.");

        Console.ReadLine();
    }

    static async Task CrawlSitemap(string sitemapUrl)
  
    {
        if (visited.Contains(sitemapUrl))
            return;

        visited.Add(sitemapUrl);

        Console.WriteLine($"\nSITEMAP: {sitemapUrl}");

        string xml = null;
        List<string> urls = new List<string>();

        try
        {
            

            xml = await HttpHelper.GetXml(sitemapUrl);

            if (xml == null)
                return;

            urls = XmlHelper.GetUrls(xml);
        }
        catch (Exception ex)
        {
            Console.WriteLine("SITEMAP HATASI: " + ex.Message);
            return;
        }

        foreach (var url in urls)
        {
            if (url.EndsWith(".xml"))
            {
                 await CrawlSitemap(url);
            }
            else
            {
                var status = await HttpHelper.GetStatusCode(url);
              
                Console.WriteLine($"{url} → {status}");

                if (status != 200)
                {
                    Console.WriteLine("❗ HATALI URL!");

                     errorList.Add($"{url} → {status}");
                }
            }
        }
        
    }
}