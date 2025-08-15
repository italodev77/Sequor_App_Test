namespace SequorWinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox comboOrders;
        private Label lblProduto;
        private PictureBox pictureProduct;
        private TextBox txtEmail;
        private DateTimePicker dtpData;
        private NumericUpDown numQuantidade;
        private ComboBox comboMateriais;
        private Label lblCycle;
        private Button btnEnviar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboOrders = new ComboBox();
            this.lblProduto = new Label();
            this.pictureProduct = new PictureBox();
            this.txtEmail = new TextBox();
            this.dtpData = new DateTimePicker();
            this.numQuantidade = new NumericUpDown();
            this.comboMateriais = new ComboBox();
            this.lblCycle = new Label();
            this.btnEnviar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).BeginInit();
            this.SuspendLayout();
            // 
            // comboOrders
            // 
            this.comboOrders.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboOrders.Location = new Point(20, 20);
            this.comboOrders.Width = 300;
            this.comboOrders.SelectedIndexChanged += new EventHandler(this.comboOrders_SelectedIndexChanged);
            // 
            // lblProduto
            // 
            this.lblProduto.Location = new Point(20, 60);
            this.lblProduto.AutoSize = true;
            this.lblProduto.Text = "Produto: -";
            // 
            // pictureProduct
            // 
            this.pictureProduct.Location = new Point(350, 20);
            this.pictureProduct.Size = new Size(300, 200);
            this.pictureProduct.BorderStyle = BorderStyle.FixedSingle;
            this.pictureProduct.SizeMode = PictureBoxSizeMode.Zoom;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new Point(20, 100);
            this.txtEmail.Width = 300;
            this.txtEmail.PlaceholderText = "Email";
            // 
            // dtpData
            // 
            this.dtpData.Location = new Point(20, 140);
            this.dtpData.Format = DateTimePickerFormat.Short;
            // 
            // numQuantidade
            // 
            this.numQuantidade.Location = new Point(20, 180);
            this.numQuantidade.Maximum = 1000000;
            this.numQuantidade.DecimalPlaces = 2;
            // 
            // comboMateriais
            // 
            this.comboMateriais.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboMateriais.Location = new Point(150, 180);
            this.comboMateriais.Width = 170;
            // 
            // lblCycle
            // 
            this.lblCycle.Location = new Point(20, 220);
            this.lblCycle.AutoSize = true;
            this.lblCycle.Text = "Tempo decorrido: 0s | CycleTime: -";
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new Point(20, 260);
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.Enabled = false;
            this.btnEnviar.Click += new EventHandler(this.btnEnviar_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new Size(680, 320);
            this.Controls.Add(this.comboOrders);
            this.Controls.Add(this.lblProduto);
            this.Controls.Add(this.pictureProduct);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.numQuantidade);
            this.Controls.Add(this.comboMateriais);
            this.Controls.Add(this.lblCycle);
            this.Controls.Add(this.btnEnviar);
            this.Text = "Sequor - Produção";
            ((System.ComponentModel.ISupportInitialize)(this.pictureProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
