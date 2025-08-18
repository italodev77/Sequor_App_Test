using System.Diagnostics;
using SequorWinForms.Models;
using SequorWinForms.Services;

namespace SequorWinForms
{
    public partial class MainForm : Form
    {
        private readonly IOrdersApiService _ordersApi;
        private readonly Stopwatch _cycleWatch = new();
        private Order? _selectedOrder;
        private readonly System.Windows.Forms.Timer _uiTimer = new();

        public MainForm(IOrdersApiService ordersApi)
        {
            InitializeComponent();

            _ordersApi = ordersApi;

            btnLoadOrders.Click += async (_, __) => await LoadOrdersAsync();
            cmbOrders.SelectedIndexChanged += (_, __) => OnOrderSelected();
            btnSend.Click += async (_, __) => await SendAsync();
            btnConsult.Click += async (_, __) => await ConsultAsync();

            _uiTimer.Interval = 250;
            _uiTimer.Tick += (_, __) => UpdateCycleInfo();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                ToggleUi(false);
                lblApiStatus.Text = "Status: carregando ordens...";

                var resp = await _ordersApi.GetOrdersAsync();
                cmbOrders.DataSource = null;
                cmbOrders.DisplayMember = nameof(Order.OrderNumber);
                cmbOrders.ValueMember = null; // mantém o objeto inteiro
                cmbOrders.DataSource = resp?.Orders ?? new List<Order>();

                lblApiStatus.Text = $"Status: {(resp?.Orders.Count ?? 0)} ordens carregadas.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao carregar ordens: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblApiStatus.Text = "Status: erro ao carregar ordens.";
            }
            finally
            {
                ToggleUi(true);
            }
        }

        private void OnOrderSelected()
        {
            _selectedOrder = cmbOrders.SelectedItem as Order;

            if (_selectedOrder != null)
            {
                cmbMaterials.DataSource = _selectedOrder.Materials;
                cmbMaterials.DisplayMember = nameof(Material.MaterialDescription);
                cmbMaterials.ValueMember = nameof(Material.MaterialCode);

     
                dgvMaterials.DataSource = null;
                dgvMaterials.DataSource = _selectedOrder.Materials;

                lblProduct.Text = $"Produto: {_selectedOrder.ProductCode} – {_selectedOrder.ProductDescription} (Ciclo: {_selectedOrder.CycleTime}s)";
                LoadProductImage(_selectedOrder.Image);

                
                lblQuantityValue.Text = _selectedOrder.Quantity.ToString("N2");

                _cycleWatch.Reset();
                _cycleWatch.Start();
                _uiTimer.Start();
            }
            else
            {
                lblProduct.Text = "Produto: -";
                cmbMaterials.DataSource = new List<Material>();
                dgvMaterials.DataSource = null;

                lblQuantityValue.Text = "-";
            }

            UpdateCycleInfo();
        }

        private async void LoadProductImage(string? imagePayload) //imagens via api
        {
            picProduct.Image = null;
            if (string.IsNullOrWhiteSpace(imagePayload)) return;

            try
            {
                byte[] bytes;

                if (imagePayload.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                {
                    var hex = imagePayload[2..];
                    bytes = Enumerable.Range(0, hex.Length / 2)
                        .Select(i => Convert.ToByte(hex.Substring(i * 2, 2), 16))
                        .ToArray();
                }
                else if (imagePayload.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    using var client = new HttpClient();
                    bytes = await client.GetByteArrayAsync(imagePayload);
                }
                else
                {
                    bytes = Convert.FromBase64String(imagePayload);
                }

                using var ms = new MemoryStream(bytes);
                picProduct.Image = Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar imagem: {ex.Message}");
            }
        }

        private void UpdateCycleInfo()
        {
            var measured = _cycleWatch.IsRunning ? _cycleWatch.Elapsed.TotalSeconds : 0;
            var required = _selectedOrder?.CycleTime ?? 0;
            lblCycleMeasured.Text = $"Tempo (medido): {measured:F1} s – Exigido: {required:F1} s";
            btnSend.Enabled = _selectedOrder != null && measured >= required;
        }

        private async Task SendAsync()
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Selecione uma ordem.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Informe o e-mail.");
                return;
            }
            if (cmbMaterials.SelectedItem is not Material selectedMaterial)
            {
                MessageBox.Show("Selecione um material.");
                return;
            }

            try
            {
                ToggleUi(false);
                var dt = dtpDate.Value;

                var req = new SetProductionRequest
                {
                    Email = txtEmail.Text.Trim(),
                    Order = _selectedOrder.OrderNumber,
                    ProductionDate = dt.ToString("yyyy-MM-dd"),
                    ProductionTime = dt.ToString("HH:mm:ss"),
                    Quantity = _selectedOrder.Quantity,
                    MaterialCode = selectedMaterial.MaterialCode,
                    CycleTime = Math.Round(_cycleWatch.Elapsed.TotalSeconds, 1)
                };

                lblApiStatus.Text = "Status: enviando apontamento...";
                var result = await _ordersApi.SetProductionAsync(req);
                if (result != null)
                {
                    lblApiStatus.Text = $"Status: {result.Status} – {result.Type} – {result.Description}";
                    if (result.Type.Equals("S", StringComparison.OrdinalIgnoreCase) || result.Status is >= 200 and < 300)
                    {
                        ClearFormAfterSuccess();
                    }
                }
                else
                {
                    lblApiStatus.Text = "Status: sem retorno do servidor.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao enviar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblApiStatus.Text = "Status: erro no envio.";
            }
            finally
            {
                ToggleUi(true);
            }
        }

        private void ClearFormAfterSuccess()
        {
            lblQuantityValue.Text = "-";
            cmbMaterials.SelectedIndex = -1;
            _cycleWatch.Reset();
            _uiTimer.Stop();
            UpdateCycleInfo();
        }

        private async Task ConsultAsync()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Informe o e-mail.");
                return;
            }
            try
            {
                ToggleUi(false);
                lblApiStatus.Text = "Status: consultando apontamentos...";
                var resp = await _ordersApi.GetProductionAsync(txtEmail.Text.Trim());
                dgvProductions.DataSource = resp?.Productions ?? new List<ProductionRecord>();
                lblApiStatus.Text = $"Status: {(resp?.Productions.Count ?? 0)} apontamentos.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha na consulta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblApiStatus.Text = "Status: erro na consulta.";
            }
            finally
            {
                ToggleUi(true);
            }
        }

        private void ToggleUi(bool enabled)
        {
            foreach (Control c in this.Controls) c.Enabled = enabled;
            if (!enabled) btnSend.Enabled = false;
        }
    }
}
