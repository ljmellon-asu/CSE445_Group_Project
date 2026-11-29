using HtmlAgilityPack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net;
using System.Web.Script.Serialization;
using System.Security.Policy;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Linq;
using WebDownloadingService;

namespace ElectiveService.Services
{

    // Represent a movie log entry
    public class LogEntry
    {
        public string Title { get; set; }
        public string ReleaseDate { get; set; }
        public string Runtime { get; set; }
        public string Director { get; set; }
        public string Description { get; set; }
        public string PosterUrl { get; set; }
        public decimal UserRating { get; set; }

    }
    // Handle logging of movie information
    public class LogService
    {
        
        private static readonly HttpClient myClient = new HttpClient();
        
        private static readonly object FileLock = new object();

        // Log movie information by fetching details from the OMDB API
        public async Task LogMovie(string title, string year, decimal rating) 
        {
     
            string key = System.Configuration.ConfigurationManager.AppSettings["OmdbApiKey"];

            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("The OMDB API key is not configured.");

      
            if (string.IsNullOrWhiteSpace(title)) {
                throw new ArgumentException("Movie title is required.", nameof(title));
            }
            if (string.IsNullOrWhiteSpace(year)) {
                throw new ArgumentException("Release year is required.", nameof(year));
            }
            
            string url = "https://www.omdbapi.com/?apikey=" + Uri.EscapeDataString(key)
                + "&t=" + Uri.EscapeDataString(title)
                + "&y=" + Uri.EscapeDataString(year);
            
            string json = await myClient.GetStringAsync(url);
            JObject movie = JObject.Parse(json);

            if ((string)movie["Response"] != "True") {
                throw new InvalidOperationException((string)movie["Error"]);
            }

            var entry = new LogEntry
            {
                Title = (string)movie["Title"],
                ReleaseDate = (string)movie["Released"],
                Runtime = (string)movie["Runtime"],
                Director = GetDirector((string)movie["Title"]),
                Description = GetTop10FromDescription(GetDescription((string)movie["Title"])),
                UserRating = rating,
                PosterUrl = (string)movie["Poster"]
            };
            // Lock file access to ensure thread safety while writing to log file
            lock (FileLock)
            {
                List<LogEntry> log = GetLog();
                log.Add(entry);

                
                string path = GetLogPath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                SaveLog(path, log);
            }

        }
        
        public List<LogEntry> GetLog() 
        {
            string path = GetLogPath();
            
        
            if (!File.Exists(path)) {
                return new List<LogEntry>();
            }
            
            // reads each Movie element from the user's XML log
            List<LogEntry> log = new List<LogEntry>();
            foreach (XElement movie in XDocument.Load(path).Root.Elements("Movie"))
            {
                log.Add(new LogEntry
                {
                    Title = (string)movie.Element("Title"),
                    ReleaseDate = (string)movie.Element("ReleaseDate"),
                    Runtime = (string)movie.Element("Runtime"),
                    Director = (string)movie.Element("Director"),
                    Description = (string)movie.Element("Description"),
                    PosterUrl = (string)movie.Element("PosterUrl"),
                    UserRating = (decimal)movie.Element("UserRating")
                });
            }
            return log;
        }

        // writes the whole log to the user's XML file
        private void SaveLog(string path, List<LogEntry> log)
        {
            XElement root = new XElement("Movies");
            foreach (LogEntry entry in log)
            {
                root.Add(new XElement("Movie",
                    new XElement("Title", entry.Title),
                    new XElement("ReleaseDate", entry.ReleaseDate),
                    new XElement("Runtime", entry.Runtime),
                    new XElement("Director", entry.Director),
                    new XElement("Description", entry.Description),
                    new XElement("PosterUrl", entry.PosterUrl),
                    new XElement("UserRating", entry.UserRating)));
            }
            new XDocument(root).Save(path);
        }
        public void ClearLog()
        {
            lock (FileLock)
            {
                string path = GetLogPath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                SaveLog(path, new List<LogEntry>());
            }
        }

        private string GetLogPath() 
        {
            if (HttpContext.Current == null ||
                HttpContext.Current.User == null ||
                HttpContext.Current.User.Identity == null ||
                !HttpContext.Current.User.Identity.IsAuthenticated ||
                string.IsNullOrWhiteSpace(HttpContext.Current.User.Identity.Name))
            {
                throw new InvalidOperationException("No authenticated member was found.");
            }

            string userId = HttpContext.Current.User.Identity.Name;
            string folder = HttpContext.Current.Server.MapPath("~/App_Data/MovieLogs");
            return Path.Combine(folder, "Movie-log-" + userId + ".xml");
        }

        //director is fetched from letterboxd com using a webdownloader service
        //since OMDB API does not provide director information
        private string GetDirector(string title) {

            //builds letterboxd url
            string filmTitleHyphens = title.Trim().ToLowerInvariant().Replace(' ', '-');
            string letterboxdURL = "https://letterboxd.com/film/" + filmTitleHyphens + "/";


            try
            {
                BasicHttpBinding binding = new BasicHttpBinding();
                binding.MaxReceivedMessageSize = 10485760;
                binding.ReaderQuotas.MaxStringContentLength = 10485760;
                EndpointAddress address = new EndpointAddress(ConfigurationManager.AppSettings["DownloadServiceUrl"]);

                ChannelFactory<IWebDownloadService> factory = new ChannelFactory<IWebDownloadService>(binding, address);
                IWebDownloadService client = factory.CreateChannel();
                string HtmlString = client.WebDownload(letterboxdURL);
                factory.Close();

                if (HtmlString.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase)) {
                    return "N/A";
                }

                var doc = new HtmlDocument();
                doc.LoadHtml(HtmlString);

                //finds the data we want in the html 
                var label = doc.DocumentNode.SelectSingleNode("//meta[@name='twitter:label1']");
                var director = doc.DocumentNode.SelectSingleNode("//meta[@name='twitter:data1']");

                if (label == null || director == null || !string.Equals(label.GetAttributeValue("content", "").Trim(), "Directed by", StringComparison.OrdinalIgnoreCase))
                {
                    return "N/A";
                }

                return HtmlEntity.DeEntitize(director.GetAttributeValue("content", "")).Trim();

            }
            catch (Exception ex)
            {
                return "N/A";
            }
        }

        //description is fetched from letterboxd.com 
        private string GetDescription(string title) {

            //builds letterboxd url
            string filmTitleHyphens = title.Trim().ToLowerInvariant().Replace(' ', '-');
            string letterboxdURL = "https://letterboxd.com/film/" + filmTitleHyphens + "/";


            try
            {
                BasicHttpBinding binding = new BasicHttpBinding();
                binding.MaxReceivedMessageSize = 10485760;
                binding.ReaderQuotas.MaxStringContentLength = 10485760;
                EndpointAddress address = new EndpointAddress(ConfigurationManager.AppSettings["DownloadServiceUrl"]);

                ChannelFactory<IWebDownloadService> factory = new ChannelFactory<IWebDownloadService>(binding, address);
                IWebDownloadService client = factory.CreateChannel();
                string HtmlString = client.WebDownload(letterboxdURL);
                factory.Close();

                if (HtmlString.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                {
                    return "N/A";
                }

                var doc = new HtmlDocument();
                doc.LoadHtml(HtmlString);


                //checks both spots the description might be in on letterboxd html result
                var descriptionNode = doc.DocumentNode.SelectSingleNode("//meta[@name='description']");

                if (descriptionNode == null)
                {
                    descriptionNode = doc.DocumentNode.SelectSingleNode(
                        "//meta[@property='og:description']");
                }

                string description = null;

                if (descriptionNode != null)
                {
                    description = descriptionNode.GetAttributeValue("content", "");
                    description = HtmlEntity.DeEntitize(description).Trim();
                    return description;

                }
                else
                {
                    return "N/A";
                }
            }

            catch (Exception ex)
            {
                return "N/A";
            }
        }


        // bellow methods will take a movie description and get the top 10 words from it
        private string GetTop10FromDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description) || description == "N/A")
            {
                return "N/A";
            }
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();

                // first use stemming service by calling it
                string stemUrl = ConfigurationManager.AppSettings["StemmingUrl"];
                string stemmedText;

                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string response = client.UploadString(stemUrl, "POST", serializer.Serialize(description));
                    stemmedText = serializer.Deserialize<string>(response);
                }

                // take output of stemming service (stemmed text) and send it as input for top10 service
                string topUrl = ConfigurationManager.AppSettings["Top10Url"];
                topUrl = topUrl.TrimEnd('/') + "/Top10FromText";
                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string response = client.UploadString(topUrl, "POST", serializer.Serialize(stemmedText));
                    string[] topWords = serializer.Deserialize<string[]>(response);
                    return string.Join(", ", topWords);
                }
            }
            catch (Exception)
            {
                return "Top 10 analysis unavailable.";
            }
        }



    }

}
 
    
     