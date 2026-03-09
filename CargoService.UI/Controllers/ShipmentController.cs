using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using CargoService.UI.Models;

public class ShipmentController : Controller
{
    private readonly HttpClient _client;

    public ShipmentController(IHttpClientFactory factory)
    {
        _client = factory.CreateClient("api");
    }

    public async Task<IActionResult> Index()
    {
        var result = await _client.GetAsync("api/shipments");

        var data = await result.Content.ReadAsStringAsync();

        var shipments = JsonSerializer.Deserialize<List<CargoShipment>>(data,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(shipments);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CargoShipment shipment)
    {
        await _client.PostAsJsonAsync("api/shipments", shipment);

        return RedirectToAction("Index");
    }
}