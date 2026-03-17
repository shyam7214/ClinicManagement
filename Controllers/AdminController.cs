using Microsoft.AspNetCore.Mvc;
using Fronthend.Models;
using System.Text.Json;
using System.Text;
using System.Net.Http.Headers;

namespace Fronthend.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "https://cmsback.sampaarsh.cloud";

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            var token = HttpContext.Session.GetString("Token");
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        private IActionResult RequireRole(string role)
        {
            var sessionRole = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(sessionRole)) return RedirectToAction("Index", "Home");
            if (sessionRole != role) return RedirectToAction("Index", "Home");
            return null!;
        }

        public async Task<IActionResult> Index()
        {
            var check = RequireRole("admin");
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"{ApiBase}/admin/clinic");
            ClinicModel clinic = new();
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                clinic = JsonSerializer.Deserialize<ClinicModel>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            return View(clinic);
        }

        public async Task<IActionResult> Users(string? success, string? error)
        {
            var check = RequireRole("admin");
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"{ApiBase}/admin/users");
            var model = new UsersPageModel { SuccessMessage = success, ErrorMessage = error };
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                model.Users = JsonSerializer.Deserialize<List<UserModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserModel model)
        {
            var check = RequireRole("admin");
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var payload = JsonSerializer.Serialize(new { name = model.Name, email = model.Email, password = model.Password, role = model.Role, phone = model.Phone });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{ApiBase}/admin/users", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Users", new { success = "User created successfully." });

            var json = await response.Content.ReadAsStringAsync();
            string? errMsg = null;
            try 
            { 
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("message", out var msg)) errMsg = msg.GetString();
                else if (root.TryGetProperty("error", out var err)) errMsg = err.GetString();
                else if (root.TryGetProperty("errors", out var errs)) errMsg = errs.ToString();
            } 
            catch { }
            return RedirectToAction("Users", new { error = errMsg ?? $"Error: {response.StatusCode}" });
        }
    }
}
