using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace SequorWinForms
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("http://demo-coleta.brazilsouth.cloudapp.azure.com:2070/") };
        private Stopwatch _stopwatch;
        private OrderDto _selectedOrder;

        public MainForm()
        {
            InitializeComponent();
            Load += async (_, __) =>
            {
                try
                {
                    var resp = await _http.GetFromJsonAsync<GetOrdersResponse>("api/orders/GetOrders");
                    comboOrders.DataSource = resp.Orders;
                    comboOrders.DisplayMember = "Order";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar ordens: {ex.Message}");
                }
            };

            var timer = new System.Windows.Forms.Timer { Interval = 500 };

            timer.Tick += (_, __) =>
            {
                if (_stopwatch != null && _selectedOrder != null)
                {
                    lblCycle.Text = $"Tempo decorrido: {(int)_stopwatch.Elapsed.TotalSeconds}s | CycleTime: {_selectedOrder.CycleTime}s";
                    btnEnviar.Enabled = _stopwatch.Elapsed.TotalSeconds >= _selectedOrder.CycleTime;
                }
            };
            timer.Start();
        }

        private void comboOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedOrder = (OrderDto)comboOrders.SelectedItem;
            lblProduto.Text = $"Produto: {_selectedOrder.ProductDescription}";
            comboMateriais.DataSource = _selectedOrder.Materials;
            comboMateriais.DisplayMember = "MaterialCode";
            _stopwatch = Stopwatch.StartNew();
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            var req = new ProductionRequest
            {
                Email = txtEmail.Text,
                Order = _selectedOrder.Order,
                ProductionDate = dtpData.Value.ToString("yyyy-MM-dd"),
                ProductionTime = DateTime.Now.ToString("HH:mm:ss"),
                Quantity = numQuantidade.Value,
                MaterialCode = ((MaterialDto)comboMateriais.SelectedItem).MaterialCode,
                CycleTime = _stopwatch.Elapsed.TotalSeconds
            };

            try
            {
                var res = await _http.PostAsJsonAsync("api/orders/SetProduction", req);
                var result = await res.Content.ReadFromJsonAsync<SetProductionResponse>();
                MessageBox.Show(result.Description);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao enviar: {ex.Message}");
            }
        }

        // DTOs
        public class GetOrdersResponse { public List<OrderDto> Orders { get; set; } }
        public class OrderDto { public string Order { get; set; } public string ProductDescription { get; set; } public double CycleTime { get; set; } public List<MaterialDto> Materials { get; set; } }
        public class MaterialDto { public string MaterialCode { get; set; } }
        public class ProductionRequest { public string Email { get; set; } public string Order { get; set; } public string ProductionDate { get; set; } public string ProductionTime { get; set; } public decimal Quantity { get; set; } public string MaterialCode { get; set; } public double CycleTime { get; set; } }
        public class SetProductionResponse { public int Status { get; set; } public string Description { get; set; } }
    }
}
