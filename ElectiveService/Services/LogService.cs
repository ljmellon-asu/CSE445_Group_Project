using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ElectiveService.Services
{

    // Represent a movie log entry
    public class LogEntry
    {
        public string Title { get; set; }
        public string ReleaseDate { get; set; }
        public string Runtime { get; set; }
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
                File.WriteAllText(path, JsonConvert.SerializeObject(log, Formatting.Indented));
            }

        }
        
        public List<LogEntry> GetLog() 
        {
            string path = GetLogPath();
            
        
            if (!File.Exists(path)) {
                return new List<LogEntry>();
            }
            
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<LogEntry>>(json) ?? new List<LogEntry>();
        }
        public void ClearLog()
        {
            lock (FileLock)
            {
                string path = GetLogPath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, "[]");
            }
        }

        private string GetLogPath() 
        {
            return HttpContext.Current.Server.MapPath("~/App_Data/Movie-log.json");
        }

    }
 }
    
     