using Microsoft.AspNetCore.Mvc;
using Fronthend.Models;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Linq;

namespace Fronthend.Controllers
{
    public class ReceptionistController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "https://cmsback.sampaarsh.cloud";

        public ReceptionistController(IHttpClientFactory httpClientFactory)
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

        private IActionResult? RequireRole()
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role)) return RedirectToAction("Index", "Home");
            if (role != "receptionist") return RedirectToAction("Index", "Home");
            return null;
        }

        public async Task<IActionResult> Index(string? success, string? error)
        {
            var check = RequireRole();
            if (check != null) return check;

            ViewBag.Success = success;
            ViewBag.Error = error;

            var client = GetAuthorizedClient();
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            
            
            var qResponse = await client.GetAsync($"{ApiBase}/queue?date={today}");
            var queue = new List<QueueModel>();
            if (qResponse.IsSuccessStatusCode)
            {
                var json = await qResponse.Content.ReadAsStringAsync();
                queue = JsonSerializer.Deserialize<List<QueueModel>>(json, options) ?? new();
            }

            
            
            var aResponse = await client.GetAsync($"{ApiBase}/appointments?date={today}");
            if (!aResponse.IsSuccessStatusCode)
            {
                aResponse = await client.GetAsync($"{ApiBase}/appointments");
            }

            if (aResponse.IsSuccessStatusCode)
            {
                var aJson = await aResponse.Content.ReadAsStringAsync();
                var apps = JsonSerializer.Deserialize<List<AppointmentModel>>(aJson, options) ?? new();
                
                
                foreach (var app in apps)
                {
                    if (!queue.Any(q => q.AppointmentId == app.Id))
                    {
                        queue.Add(new QueueModel 
                        { 
                            FlatAppointmentId = app.Id, 
                            FlatPatientName = app.PatientName, 
                            Status = app.Status ?? "Waiting",
                            Appointment = new AppointmentInQueue { Id = app.Id } 
                        });
                    }
                }
            }
            return View(queue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var check = RequireRole();
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var payload = JsonSerializer.Serialize(new { status = status }, options);
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiBase}/queue/{id}")
            {
                Content = content
            };
            
            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { success = "Queue updated successfully!" });

            var errorContent = await response.Content.ReadAsStringAsync();
            return RedirectToAction("Index", new { error = $"Failed to update queue: {errorContent}" });
        }
    }
}
