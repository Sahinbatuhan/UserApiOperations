using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SenswiseCaseStudy.MVC.Models;
using System.Text;

namespace SenswiseCaseStudy.MVC.Controllers
{
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("UserApi");
            var response = await client.GetAsync("User");

            if (!response.IsSuccessStatusCode)
                return View(new List<UserVM>());

            var json = await response.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserVM>>(json);
            return View(users);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(UserVM user)
        {
            var client = _httpClientFactory.CreateClient("UserApi");
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("User", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(user);
        }
    }
}
