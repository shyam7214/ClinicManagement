using Microsoft.AspNetCore.Mvc;
using Fronthend.Models;
using System.Text.Json;
using System.Text;

namespace Fronthend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "https://cmsback.sampaarsh.cloud";

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            {
                var role = HttpContext.Session.GetString("Role");
                return RedirectToRoleDashboard(role);
            }
            return View(new LoginModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient();
            var payload = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync($"{ApiBase}/auth/login", content);
                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);

                if (!response.IsSuccessStatusCode)
                {
                    model.ErrorMessage = doc.RootElement.TryGetProperty("message", out var msg) ? msg.GetString() : "Login failed.";
                    return View(model);
                }

                var token = doc.RootElement.GetProperty("token").GetString();
                var payload64 = token!.Split('.')[1];
                var padded = payload64.PadRight(payload64.Length + (4 - payload64.Length % 4) % 4, '=');
                var decoded = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(padded)));
                var role = decoded.RootElement.GetProperty("role").GetString()!.ToLower();

                HttpContext.Session.SetString("Token", token);
                HttpContext.Session.SetString("Role", role);

                return RedirectToRoleDashboard(role);
            }
            catch
            {
                model.ErrorMessage = "Could not connect to the server.";
                return View(model);
            }
        }

        private IActionResult RedirectToRoleDashboard(string? role) => role switch
        {
            "admin" => RedirectToAction("Index", "Admin"),
            "doctor" => RedirectToAction("Index", "Doctor"),
            "receptionist" => RedirectToAction("Index", "Receptionist"),
            "patient" => RedirectToAction("Index", "Patient"),
            _ => RedirectToAction("Index")
        };

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
