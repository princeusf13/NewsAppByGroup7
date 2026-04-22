using Microsoft.AspNetCore.Mvc;
using NewsAppByGroup7.Models;
using System.Text.Json;

namespace NewsAppByGroup7.Controllers
{
    public class NewsController : Controller
    {

        private readonly HttpClient _httpClient;

        public NewsController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            string apiKey = "18bb7f140f7a4f8f9f22c89d329ca346"; 
            string url = $"https://newsapi.org/v2/top-headlines?country=us&category=business&apiKey={apiKey}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<NewsViewModel>()); 
            }

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var newsResponse = JsonSerializer.Deserialize<NewsResponse>(json, options);

            // Convert to ViewModel
            var newsList = newsResponse?.Articles?.Select(a => new NewsViewModel
            {
                SourceName = a.Source?.Name,
                Title = a.Title,
                Url = a.Url
            }).ToList();

            return View(newsList);
        }
    }
}
