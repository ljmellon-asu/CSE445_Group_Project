using ElectiveService.Services;
using ElectiveService.UserControl;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService.SitePages
{
    public partial class memberPage : System.Web.UI.Page
    {
        private static readonly HttpClient ApiClient = new HttpClient(
            new HttpClientHandler { UseCookies = false });
        protected void Page_Load(object sender, EventArgs e)
        {
  
        }

        protected void defaultButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/Default.aspx");
        }

        protected void logButton_Click(object sender, EventArgs e)
        {
            // Validate the input fields
            string title = TitleTbox.Text.Trim();
            string year = YearTbox.Text.Trim();
            decimal rating;
            if (!decimal.TryParse(RatingTbox.Text, out rating))
            {
                StatusLabel.Text = "Enter a valid number for the rating.";
                StatusLabel.Visible = true;
                return;
            }


            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(year) || string.IsNullOrEmpty(RatingTbox.Text))
            {
                StatusLabel.Text = "Enter a valid title, year and rating.";
                StatusLabel.Visible = true;
                return;
            }
            // Log the movie asynchronously
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    var request = new
                    {
                        Title = title,
                        Year = year,
                        UserRating = rating
                    };
                    using (var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json"))
                    using (var apiRequest = CreateLogRequest(HttpMethod.Post))
                    {
                        apiRequest.Content = content;
                        using (var response = await ApiClient.SendAsync(apiRequest))
                        {
                            response.EnsureSuccessStatusCode();
                        }
                    }

                    StatusLabel.Text = "Movie was successfully logged!";
                }
                catch (HttpRequestException ex)
                {
                    StatusLabel.Text = "The log API request failed: " + ex.Message;
                }
                StatusLabel.Visible = true;
            }));
        }

        // Event handler for the show log button click event
        protected void showLogButton_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    var log = await GetLogFromApi();
                    LogRepeater.DataSource = log;
                    LogRepeater.DataBind();
                    EmptyLogMessage.Visible = (log.Count == 0);
                    StatusLabel.Visible = false;
                }
                catch (HttpRequestException ex)
                {
                    ShowApiError(ex);
                }
            }));
        }

        // Event handler for the clear log button click event
        protected void ClearButton_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    using (var request = CreateLogRequest(HttpMethod.Delete))
                    using (var response = await ApiClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                    }

                    LogRepeater.DataSource = new List<LogEntry>();
                    LogRepeater.DataBind();
                    EmptyLogMessage.Visible = true;
                    StatusLabel.Visible = false;
                }
                catch (HttpRequestException ex)
                {
                    ShowApiError(ex);
                }
            }));
        }

        private async Task<List<LogEntry>> GetLogFromApi()
        {
            using (var request = CreateLogRequest(HttpMethod.Get))
            using (var response = await ApiClient.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<LogEntry>>(json) ?? new List<LogEntry>();
            }
        }

        private HttpRequestMessage CreateLogRequest(HttpMethod method)
        {
            var request = new HttpRequestMessage(method, GetLogApiUrl());
            var cookie = Request.Cookies[FormsAuthentication.FormsCookieName];

            if (cookie != null)
                request.Headers.Add("Cookie", cookie.Name + "=" + cookie.Value);

            return request;
        }

        private string GetLogApiUrl()
        {
            return Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/api/log");
        }

        private void ShowApiError(HttpRequestException ex)
        {
            StatusLabel.Text = "The log API request failed: " + ex.Message;
            StatusLabel.Visible = true;
        }

        protected void changePwordNav_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/changePass.aspx");
        }
    }

}
