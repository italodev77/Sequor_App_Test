using SequorWinForms.Models;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using static SequorWinForms.MainForm;
using GetOrdersResponse = SequorWinForms.Models.GetOrdersResponse;

namespace SequorWinForms.Services
{
    public class ApiService
    {
        // Troque aqui para usar o ambiente de demonstração do PDF, se preferir
        
        public const string ApiBaseUrl = "http://localhost:5115"; // sua API local

        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _json;

        public ApiService(HttpClient? httpClient = null)
        {
            _http = httpClient ?? new HttpClient { BaseAddress = new Uri(ApiBaseUrl) };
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
}
