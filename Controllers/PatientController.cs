using Microsoft.AspNetCore.Mvc;
using Fronthend.Models;
using System.Text.Json;
using System.Text;
using System.Net.Http.Headers;

namespace Fronthend.Controllers
{
    public class PatientController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "https://cmsback.sampaarsh.cloud";

        public PatientController(IHttpClientFactory httpClientFactory)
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
            if (role != "patient") return RedirectToAction("Index", "Home");
            return null;
        }

        public async Task<IActionResult> Index(string? success, string? error)
        {
            var check = RequireRole();
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var model = new PatientDashboardModel { SuccessMessage = success, ErrorMessage = error };

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var apptResp = await client.GetAsync($"{ApiBase}/appointments/my");
            if (apptResp.IsSuccessStatusCode)
            {
                var json = await apptResp.Content.ReadAsStringAsync();
                model.Appointments = JsonSerializer.Deserialize<List<AppointmentModel>>(json, options) ?? new();
            }

            var presResp = await client.GetAsync($"{ApiBase}/prescriptions/my");
            if (presResp.IsSuccessStatusCode)
            {
                var json = await presResp.Content.ReadAsStringAsync();
                model.Prescriptions = JsonSerializer.Deserialize<List<PrescriptionModel>>(json, options) ?? new();
            }

            var repResp = await client.GetAsync($"{ApiBase}/reports/my");
            if (repResp.IsSuccessStatusCode)
            {
                var json = await repResp.Content.ReadAsStringAsync();
                model.Reports = JsonSerializer.Deserialize<List<ReportModel>>(json, options) ?? new();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointmentRequest model)
        {
            var check = RequireRole();
            if (check != null) return check;

            var client = GetAuthorizedClient();
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var payload = JsonSerializer.Serialize(model, options);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{ApiBase}/appointments", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { success = "Appointment booked successfully!" });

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

            return RedirectToAction("Index", new { error = errMsg ?? "Failed to book appointment." });
        }
    }
}
