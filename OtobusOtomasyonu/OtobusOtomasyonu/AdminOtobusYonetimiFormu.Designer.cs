namespace OtobusOtomasyonu
{
    partial class AdminOtobusYonetimiFormu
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
            lblFirma = new Label();
            cmbFirmalar = new ComboBox();
            lblPlaka = new Label();
            txtPlaka = new TextBox();
            lblKoltuk = new Label();
            nudKoltukSayisi = new NumericUpDown();
            btnEkle = new Button();
            btnSil = new Button();
            dgvOtobusler = new DataGridView();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)nudKoltukSayisi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOtobusler).BeginInit();
            SuspendLayout();
            // 
            // lblFirma
            // 
            lblFirma.AutoSize = true;
            lblFirma.Location = new Point(20, 20);
            lblFirma.Name = "lblFirma";
            lblFirma.Size = new Size(80, 15);
            lblFirma.TabIndex = 0;
            lblFirma.Text = "Firma Seçiniz";
            // 
            // cmbFirmalar
            // 
            cmbFirmalar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFirmalar.Location = new Point(140, 16);
            cmbFirmalar.Name = "cmbFirmalar";
            cmbFirmalar.Size = new Size(200, 23);
            cmbFirmalar.TabIndex = 1;
            cmbFirmalar.SelectedIndexChanged += cmbFirmalar_SelectedIndexChanged;
            // 
            // lblPlaka
            // 
            lblPlaka.AutoSize = true;
            lblPlaka.Location = new Point(20, 60);
            lblPlaka.Name = "lblPlaka";
            lblPlaka.Size = new Size(36, 15);
            lblPlaka.TabIndex = 2;
            lblPlaka.Text = "Plaka";
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(140, 56);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(200, 23);
            txtPlaka.TabIndex = 3;
            // 
            // lblKoltuk
            // 
            lblKoltuk.AutoSize = true;
            lblKoltuk.Location = new Point(20, 100);
            lblKoltuk.Name = "lblKoltuk";
            lblKoltuk.Size = new Size(77, 15);
            lblKoltuk.TabIndex = 4;
            lblKoltuk.Text = "Koltuk Sayısı";
            // 
            // nudKoltukSayisi
            // 
            nudKoltukSayisi.Location = new Point(140, 96);
            nudKoltukSayisi.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudKoltukSayisi.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudKoltukSayisi.Name = "nudKoltukSayisi";
            nudKoltukSayisi.Size = new Size(120, 23);
            nudKoltukSayisi.TabIndex = 5;
            nudKoltukSayisi.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(140, 136);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 25);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(225, 136);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 25);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // dgvOtobusler
            // 
            dgvOtobusler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOtobusler.BackgroundColor = Color.White;
            dgvOtobusler.Location = new Point(20, 180);
            dgvOtobusler.Name = "dgvOtobusler";
            dgvOtobusler.ReadOnly = true;
            dgvOtobusler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOtobusler.Size = new Size(500, 250);
            dgvOtobusler.TabIndex = 8;
            dgvOtobusler.CellClick += dgvOtobusler_CellClick;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(224, 224, 224);
            btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.Black;
            btnGuncelle.Location = new Point(306, 136);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 28);
            btnGuncelle.TabIndex = 13;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // AdminOtobusYonetimiFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(550, 450);
            Controls.Add(btnGuncelle);
            Controls.Add(lblFirma);
            Controls.Add(cmbFirmalar);
            Controls.Add(lblPlaka);
            Controls.Add(txtPlaka);
            Controls.Add(lblKoltuk);
            Controls.Add(nudKoltukSayisi);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(dgvOtobusler);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "AdminOtobusYonetimiFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Otobüs Yönetimi";
            Load += AdminOtobusYonetimiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)nudKoltukSayisi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOtobusler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirma;
        private ComboBox cmbFirmalar;
        private Label lblPlaka;
        private TextBox txtPlaka;
        private Label lblKoltuk;
        private NumericUpDown nudKoltukSayisi;
        private Button btnEkle;
        private Button btnSil;
        private DataGridView dgvOtobusler;
        private Button btnGuncelle;
    }
}
