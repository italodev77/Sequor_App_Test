using SequorWinForms.Models;
using SequorWinForms.Services;
using System.Net.Http.Json;
using System.Text.Json;

public class ProductsApiService : IProductionsApiService    
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json;

    public ProductsApiService(HttpClient httpClient)
    {
        _http = httpClient;
        _json = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<GetProductionResponse?> GetProductsAsync(CancellationToken ct = default)
    {
        var url = new Uri(_http.BaseAddress!, "/api/products");
        return await _http.GetFromJsonAsync<GetProductionResponse>(url, _json, ct);
    }

    public async Task<SetProductionResponse?> CreateProductAsync(SetProductionResponse request, CancellationToken ct = default)
    {
        var url = new Uri(_http.BaseAddress!, "/api/products");
        using var resp = await _http.PostAsJsonAsync(url, request, _json, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<SetProductionResponse>(_json, ct);
    }
}
