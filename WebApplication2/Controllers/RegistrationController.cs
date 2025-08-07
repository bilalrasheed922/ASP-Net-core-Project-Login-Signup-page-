using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using WebApplication2.Models;

public class RegistrationController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public RegistrationController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(Registration model)
    {
        var client = _httpClientFactory.CreateClient();
        var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("https://localhost:7140/api/Registration/login", content);
        var result = await response.Content.ReadAsStringAsync();

        if (result.Contains("Valid"))
            ViewBag.Message = "✅ Login Successful!";
        else
            ViewBag.Message = "❌ Invalid credentials.";

        return View();
    }

    [HttpGet]
    public IActionResult Registration()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(Registration model)
    {
        model.IsActive = 1;

        var client = _httpClientFactory.CreateClient();
        var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("http://localhost:5000/api/Registration/registration", content);
        var result = await response.Content.ReadAsStringAsync();

        ViewBag.Message = result;
        return View("Registration");
    }
}
