using SequorWinForms.Models;
using SequorWinForms.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SequorWinForms
{
    partial class MainForm
    {
        private IContainer components = null!;
        private ComboBox cmbOrders = null!;
        private ComboBox cmbMaterials = null!;
        private TextBox txtEmail = null!;
        private DateTimePicker dtpDate = null!;
        private Label lblQuantityValue = null!;
        private Label lblProduct = null!;
        private PictureBox picProduct = null!;
        private Label lblCycleMeasured = null!;
        private Button btnSend = null!;
        private Button btnLoadOrders = null!;
        private Button btnConsult = null!;
        private DataGridView dgvProductions = null!;
        private DataGridView dgvMaterials = null!;
        private Label lblApiStatus = null!;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.Text = "Sequor – Apontamento de Produção";
            this.Width = 1200; this.Height = 700;

            var lblEmail = new Label { Left = 20, Top = 20, Width = 80, Text = "E-mail:" };
            txtEmail = new TextBox { Left = 100, Top = 16, Width = 280 };

            btnLoadOrders = new Button { Left = 400, Top = 14, Width = 140, Height = 28, Text = "Carregar Ordens" };

            var lblOrder = new Label { Left = 20, Top = 60, Width = 80, Text = "Ordem:" };
            cmbOrders = new ComboBox { Left = 100, Top = 56, Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };

            lblProduct = new Label { Left = 20, Top = 96, Width = 520, Height = 40, Text = "Produto: -" };
            picProduct = new PictureBox { Left = 560, Top = 16, Width = 128, Height = 128, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };

            dgvMaterials = new DataGridView
            {
                Left = 700,
                Top = 16,
                Width = 460,
                Height = 128,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvMaterials.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaterialCode", HeaderText = "Código" });
            dgvMaterials.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaterialDescription", HeaderText = "Descrição" });

            var lblMaterial = new Label { Left = 20, Top = 152, Width = 80, Text = "Material:" };
            cmbMaterials = new ComboBox { Left = 100, Top = 148, Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDate = new Label { Left = 20, Top = 192, Width = 80, Text = "Data:" };
            dtpDate = new DateTimePicker { Left = 100, Top = 188, Width = 160, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm:ss" };

            var lblQty = new Label { Left = 280, Top = 192, Width = 80, Text = "Quantidade:" };
            lblQuantityValue = new Label
            {
                Left = 360,
                Top = 192,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Text = "-"
            };

            lblCycleMeasured = new Label { Left = 20, Top = 228, Width = 560, Text = "Tempo (medido): 0 s – Exigido: - s" };

            btnSend = new Button { Left = 20, Top = 264, Width = 120, Height = 32, Text = "Enviar", Enabled = false };
            btnConsult = new Button { Left = 152, Top = 264, Width = 160, Height = 32, Text = "Consultar apontamentos" };

            lblApiStatus = new Label { Left = 20, Top = 308, Width = 900, Height = 24, Text = "Status: -" };

            dgvProductions = new DataGridView
            {
                Left = 20,
                Top = 340,
                Width = 1140,
                Height = 280,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[] {
                lblEmail, txtEmail, btnLoadOrders, lblOrder, cmbOrders, lblProduct, picProduct,
                dgvMaterials, lblMaterial, cmbMaterials, lblDate, dtpDate, lblQty, lblQuantityValue,
                lblCycleMeasured, btnSend, btnConsult, lblApiStatus, dgvProductions
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
