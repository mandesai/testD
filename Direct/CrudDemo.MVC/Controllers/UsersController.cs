using CrudDemo.Data.DTOs;
using CrudDemo.Data.Models;
using CrudDemo.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudDemo.MVC.Controllers
{
    public class UsersController : Controller
    {
        private readonly HttpClient _client;
        private readonly string api = "https://localhost:7188/api/User";

        public UsersController(IHttpClientFactory http)
        {
            _client = http.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            AddToken();

            var response = await _client.GetFromJsonAsync<ApiResponseList<User>>(api);

            if (response == null || response.Data == null)
                return View(new List<User>());

            return View(response.Data);
        }


        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            await _client.PostAsJsonAsync($"{api}/register", dto);
            return RedirectToAction("Index");
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var res = await _client.PostAsJsonAsync($"{api}/login", dto);
            var response = await res.Content.ReadFromJsonAsync<LoginResponse>();

            if (response == null || !response.Success || string.IsNullOrEmpty(response.Data))
                return RedirectToAction("Login"); // OR show error

            HttpContext.Session.SetString("token", response.Data);
            return RedirectToAction("Index");
        }


        private void AddToken()
        {
            var token = HttpContext.Session.GetString("token");
            if (!string.IsNullOrEmpty(token))
                _client.DefaultRequestHeaders.Authorization =
                  new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }


        public async Task<IActionResult> Edit(int id)
        {
            AddToken();
            var resp = await _client.GetFromJsonAsync<ApiResponseSingle<User>>($"{api}/{id}");
            return View(resp?.Data);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, User user)
        {
            await _client.PutAsJsonAsync($"{api}/{id}", user);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddToken();
            await _client.DeleteAsync($"{api}/{id}");
            return RedirectToAction("Index");
        }

    }
}
