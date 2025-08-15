using SequorWinForms.Models;
using SequorWinForms.Services;
using System.Net.Http.Json;
using System.Text.Json;

public class OrdersApiService : IOrdersApiService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json;

    public OrdersApiService(HttpClient httpClient)
    {
        _http = httpClient;
        _json = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<GetOrdersResponse?> GetOrdersAsync(CancellationToken ct = default)
    {
        var url = new Uri(_http.BaseAddress!, "/api/orders/GetOrders");
        return await _http.GetFromJsonAsync<GetOrdersResponse>(url, _json, ct);
    }

    public async Task<SetProductionResponse?> SetProductionAsync(SetProductionRequest request, CancellationToken ct = default)
    {
        var url = new Uri(_http.BaseAddress!, "/api/orders/SetProduction");
        using var resp = await _http.PostAsJsonAsync(url, request, _json, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<SetProductionResponse>(_json, ct);
    }

    public async Task<GetProductionResponse?> GetProductionAsync(string email, CancellationToken ct = default)
    {
        var url = new Uri(_http.BaseAddress!, $"/api/orders/GetProduction?email={Uri.EscapeDataString(email)}");
        return await _http.GetFromJsonAsync<GetProductionResponse>(url, _json, ct);
    }
}
