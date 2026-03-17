namespace OtobusOtomasyonu_
{
    partial class AnaSayfaFormu : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tsmiBiletAl = new ToolStripMenuItem();
            tsmiHakkimizda = new ToolStripMenuItem();
            tsmiDestek = new ToolStripMenuItem();
            girişYapToolStripMenuItem = new ToolStripMenuItem();
            adminGirişiToolStripMenuItem = new ToolStripMenuItem();
            panelArama = new Panel();
            lblNereden = new Label();
            cmbNereden = new ComboBox();
            lblNereye = new Label();
            cmbNereye = new ComboBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            btnAra = new Button();
            dgvSeferler = new DataGridView();
            menuStrip1.SuspendLayout();
            panelArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSeferler).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmiBiletAl, tsmiHakkimizda, tsmiDestek, girişYapToolStripMenuItem, adminGirişiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 2;
            // 
            // tsmiBiletAl
            // 
            tsmiBiletAl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsmiBiletAl.Name = "tsmiBiletAl";
            tsmiBiletAl.Size = new Size(59, 20);
            tsmiBiletAl.Text = "Bilet Al";
            tsmiBiletAl.Click += tsmiBiletAl_Click;
            // 
            // tsmiHakkimizda
            // 
            tsmiHakkimizda.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsmiHakkimizda.Name = "tsmiHakkimizda";
            tsmiHakkimizda.Size = new Size(84, 20);
            tsmiHakkimizda.Text = "Hakkımızda";
            // 
            // tsmiDestek
            // 
            tsmiDestek.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsmiDestek.Name = "tsmiDestek";
            tsmiDestek.Size = new Size(59, 20);
            tsmiDestek.Text = "Destek";
            tsmiDestek.Click += tsmiDestek_Click;
            // 
            // girişYapToolStripMenuItem
            // 
            girişYapToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            girişYapToolStripMenuItem.Name = "girişYapToolStripMenuItem";
            girişYapToolStripMenuItem.Size = new Size(44, 20);
            girişYapToolStripMenuItem.Text = "Giriş";
            girişYapToolStripMenuItem.Click += girişYapToolStripMenuItem_Click;
            // 
            // adminGirişiToolStripMenuItem
            // 
            adminGirişiToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            adminGirişiToolStripMenuItem.Name = "adminGirişiToolStripMenuItem";
            adminGirişiToolStripMenuItem.Size = new Size(86, 20);
            adminGirişiToolStripMenuItem.Text = "Admin Girişi";
            adminGirişiToolStripMenuItem.Click += adminGirişiToolStripMenuItem_Click;
            // 
            // panelArama
            // 
            panelArama.BackColor = Color.FromArgb(255, 128, 0);
            panelArama.Controls.Add(lblNereden);
            panelArama.Controls.Add(cmbNereden);
            panelArama.Controls.Add(lblNereye);
            panelArama.Controls.Add(cmbNereye);
            panelArama.Controls.Add(lblTarih);
            panelArama.Controls.Add(dtpTarih);
            panelArama.Controls.Add(btnAra);
            panelArama.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelArama.Location = new Point(0, 24);
            panelArama.Name = "panelArama";
            panelArama.Size = new Size(800, 127);
            panelArama.TabIndex = 1;
            // 
            // lblNereden
            // 
            lblNereden.AutoSize = true;
            lblNereden.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblNereden.ForeColor = Color.White;
            lblNereden.Location = new Point(21, 35);
            lblNereden.Name = "lblNereden";
            lblNereden.Size = new Size(74, 21);
            lblNereden.TabIndex = 0;
            lblNereden.Text = "Nereden";
            // 
            // cmbNereden
            // 
            cmbNereden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereden.Location = new Point(111, 35);
            cmbNereden.Name = "cmbNereden";
            cmbNereden.Size = new Size(180, 23);
            cmbNereden.TabIndex = 1;
            // 
            // lblNereye
            // 
            lblNereye.AutoSize = true;
            lblNereye.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblNereye.ForeColor = Color.White;
            lblNereye.Location = new Point(321, 35);
            lblNereye.Name = "lblNereye";
            lblNereye.Size = new Size(63, 21);
            lblNereye.TabIndex = 2;
            lblNereye.Text = "Nereye";
            // 
            // cmbNereye
            // 
            cmbNereye.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereye.Location = new Point(401, 35);
            cmbNereye.Name = "cmbNereye";
            cmbNereye.Size = new Size(180, 23);
            cmbNereye.TabIndex = 3;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblTarih.ForeColor = Color.White;
            lblTarih.Location = new Point(21, 80);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(44, 21);
            lblTarih.TabIndex = 4;
            lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(111, 80);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(180, 23);
            dtpTarih.TabIndex = 5;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.White;
            btnAra.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAra.ForeColor = SystemColors.ControlText;
            btnAra.Location = new Point(401, 75);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(120, 32);
            btnAra.TabIndex = 6;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click;
            // 
            // dgvSeferler
            // 
            dgvSeferler.AllowUserToAddRows = false;
            dgvSeferler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSeferler.Location = new Point(0, 157);
            dgvSeferler.Name = "dgvSeferler";
            dgvSeferler.ReadOnly = true;
            dgvSeferler.Size = new Size(800, 293);
            dgvSeferler.TabIndex = 0;
            // 
            // AnaSayfaFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSeferler);
            Controls.Add(panelArama);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "AnaSayfaFormu";
            Text = "Ana Sayfa";
            Load += AnaSayfaFormu_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelArama.ResumeLayout(false);
            panelArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSeferler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsmiBiletAl;
        private ToolStripMenuItem tsmiHakkimizda;
        private ToolStripMenuItem tsmiDestek;

        private Panel panelArama;
        private Label lblNereden;
        private Label lblNereye;
        private Label lblTarih;
        private ComboBox cmbNereden;
        private ComboBox cmbNereye;
        private DateTimePicker dtpTarih;
        private Button btnAra;

        private DataGridView dgvSeferler;
        private ToolStripMenuItem girişYapToolStripMenuItem;
        private ToolStripMenuItem adminGirişiToolStripMenuItem;
    }
}
