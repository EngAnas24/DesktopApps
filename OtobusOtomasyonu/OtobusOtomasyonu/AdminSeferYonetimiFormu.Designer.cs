namespace OtobusOtomasyonu
{
    partial class AdminSeferYonetimiFormu : Form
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbGuzergah = new ComboBox();
            cmbOtobus = new ComboBox();
            dtpKalkis = new DateTimePicker();
            nudUcret = new NumericUpDown();
            btnEkle = new Button();
            btnSil = new Button();
            dgvSeferler = new DataGridView();
            menuStrip1 = new MenuStrip();
            otobusYönetimiToolStripMenuItem = new ToolStripMenuItem();
            güzergahYonetimiToolStripMenuItem = new ToolStripMenuItem();
            gelenMasajlerToolStripMenuItem = new ToolStripMenuItem();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSeferler).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(9, 48);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Güzergah";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(9, 88);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Otobüs";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(9, 128);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "Kalkış Zamanı";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label4.ForeColor = Color.WhiteSmoke;
            label4.Location = new Point(9, 168);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 6;
            label4.Text = "Ücret";
            // 
            // cmbGuzergah
            // 
            cmbGuzergah.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGuzergah.Location = new Point(129, 48);
            cmbGuzergah.Name = "cmbGuzergah";
            cmbGuzergah.Size = new Size(220, 23);
            cmbGuzergah.TabIndex = 1;
            // 
            // cmbOtobus
            // 
            cmbOtobus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOtobus.Location = new Point(129, 88);
            cmbOtobus.Name = "cmbOtobus";
            cmbOtobus.Size = new Size(220, 23);
            cmbOtobus.TabIndex = 3;
            // 
            // dtpKalkis
            // 
            dtpKalkis.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpKalkis.Format = DateTimePickerFormat.Custom;
            dtpKalkis.Location = new Point(129, 128);
            dtpKalkis.Name = "dtpKalkis";
            dtpKalkis.ShowUpDown = true;
            dtpKalkis.Size = new Size(220, 23);
            dtpKalkis.TabIndex = 5;
            // 
            // nudUcret
            // 
            nudUcret.DecimalPlaces = 2;
            nudUcret.Location = new Point(129, 168);
            nudUcret.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(120, 23);
            nudUcret.TabIndex = 7;
            nudUcret.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(224, 224, 224);
            btnEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEkle.ForeColor = Color.Black;
            btnEkle.Location = new Point(129, 208);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 31);
            btnEkle.TabIndex = 8;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(224, 224, 224);
            btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSil.ForeColor = Color.Black;
            btnSil.Location = new Point(209, 208);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 31);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvSeferler
            // 
            dgvSeferler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSeferler.BackgroundColor = Color.White;
            dgvSeferler.Location = new Point(15, 270);
            dgvSeferler.Name = "dgvSeferler";
            dgvSeferler.ReadOnly = true;
            dgvSeferler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSeferler.Size = new Size(729, 198);
            dgvSeferler.TabIndex = 10;
            dgvSeferler.CellClick += dgvSeferler_CellClick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { otobusYönetimiToolStripMenuItem, güzergahYonetimiToolStripMenuItem, gelenMasajlerToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(760, 25);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // otobusYönetimiToolStripMenuItem
            // 
            otobusYönetimiToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            otobusYönetimiToolStripMenuItem.Name = "otobusYönetimiToolStripMenuItem";
            otobusYönetimiToolStripMenuItem.Size = new Size(124, 21);
            otobusYönetimiToolStripMenuItem.Text = "Otobus Yönetimi";
            otobusYönetimiToolStripMenuItem.Click += otobusYönetimiToolStripMenuItem_Click;
            // 
            // güzergahYonetimiToolStripMenuItem
            // 
            güzergahYonetimiToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            güzergahYonetimiToolStripMenuItem.Name = "güzergahYonetimiToolStripMenuItem";
            güzergahYonetimiToolStripMenuItem.Size = new Size(137, 21);
            güzergahYonetimiToolStripMenuItem.Text = "Güzergah Yonetimi";
            güzergahYonetimiToolStripMenuItem.Click += güzergahYonetimiToolStripMenuItem_Click;
            // 
            // gelenMasajlerToolStripMenuItem
            // 
            gelenMasajlerToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            gelenMasajlerToolStripMenuItem.Name = "gelenMasajlerToolStripMenuItem";
            gelenMasajlerToolStripMenuItem.Size = new Size(111, 21);
            gelenMasajlerToolStripMenuItem.Text = "Gelen Masajler";
            gelenMasajlerToolStripMenuItem.Click += gelenMasajlerToolStripMenuItem_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(224, 224, 224);
            btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.Black;
            btnGuncelle.Location = new Point(290, 208);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 31);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // AdminSeferYonetimiFormu
            // 
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(760, 470);
            Controls.Add(btnGuncelle);
            Controls.Add(label1);
            Controls.Add(cmbGuzergah);
            Controls.Add(label2);
            Controls.Add(cmbOtobus);
            Controls.Add(label3);
            Controls.Add(dtpKalkis);
            Controls.Add(label4);
            Controls.Add(nudUcret);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(dgvSeferler);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MainMenuStrip = menuStrip1;
            Name = "AdminSeferYonetimiFormu";
            Text = "Sefer Yönetimi";
            Load += AdminSeferYonetimiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSeferler).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1, label2, label3, label4;
        private ComboBox cmbGuzergah, cmbOtobus;
        private DateTimePicker dtpKalkis;
        private NumericUpDown nudUcret;
        private Button btnEkle, btnSil;
        private DataGridView dgvSeferler;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem otobusYönetimiToolStripMenuItem;
        private ToolStripMenuItem güzergahYonetimiToolStripMenuItem;
        private ToolStripMenuItem gelenMasajlerToolStripMenuItem;
        private Button btnGuncelle;
    }
}
