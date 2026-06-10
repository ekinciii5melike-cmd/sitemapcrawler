using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace sitemapcrawler.Helpers
{
    class XmlHelper
    {
        public static List<string> GetUrls(string xml)
        {
            var urls = new List<string>();

            try
            {
                var doc = XDocument.Parse(xml);

                var locs = doc.Descendants()
                              .Where(x => x.Name.LocalName == "loc");

                foreach (var loc in locs)
                {
                    urls.Add(loc.Value);
                }
            }
            catch
            {
                
            }

            return urls;
        }
    }
}
