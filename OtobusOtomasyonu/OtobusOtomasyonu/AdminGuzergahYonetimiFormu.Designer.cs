namespace OtobusOtomasyonu
{
    partial class AdminGuzergahYonetimiFormu : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbNereden = new ComboBox();
            cmbNereye = new ComboBox();
            nudMesafeKm = new NumericUpDown();
            btnEkle = new Button();
            btnSil = new Button();
            dgvGuzergahlar = new DataGridView();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMesafeKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGuzergahlar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Nereden";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Nereye";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 100);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "Mesafe (Km)";
            // 
            // cmbNereden
            // 
            cmbNereden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereden.Location = new Point(140, 20);
            cmbNereden.Name = "cmbNereden";
            cmbNereden.Size = new Size(180, 23);
            cmbNereden.TabIndex = 1;
            // 
            // cmbNereye
            // 
            cmbNereye.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereye.Location = new Point(140, 60);
            cmbNereye.Name = "cmbNereye";
            cmbNereye.Size = new Size(180, 23);
            cmbNereye.TabIndex = 3;
            // 
            // nudMesafeKm
            // 
            nudMesafeKm.Location = new Point(140, 100);
            nudMesafeKm.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudMesafeKm.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMesafeKm.Name = "nudMesafeKm";
            nudMesafeKm.Size = new Size(120, 23);
            nudMesafeKm.TabIndex = 5;
            nudMesafeKm.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudMesafeKm.ValueChanged += nudMesafeKm_ValueChanged;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(224, 224, 224);
            btnEkle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEkle.ForeColor = Color.Black;
            btnEkle.Location = new Point(140, 140);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 31);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(224, 224, 224);
            btnSil.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSil.ForeColor = Color.Black;
            btnSil.Location = new Point(220, 140);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 31);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvGuzergahlar
            // 
            dgvGuzergahlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuzergahlar.BackgroundColor = Color.White;
            dgvGuzergahlar.Location = new Point(20, 190);
            dgvGuzergahlar.Name = "dgvGuzergahlar";
            dgvGuzergahlar.ReadOnly = true;
            dgvGuzergahlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuzergahlar.Size = new Size(520, 220);
            dgvGuzergahlar.TabIndex = 8;
            dgvGuzergahlar.CellClick += dgvGuzergahlar_CellClick;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(224, 224, 224);
            btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.Black;
            btnGuncelle.Location = new Point(301, 140);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 31);
            btnGuncelle.TabIndex = 13;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // AdminGuzergahYonetimiFormu
            // 
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(580, 430);
            Controls.Add(btnGuncelle);
            Controls.Add(label1);
            Controls.Add(cmbNereden);
            Controls.Add(label2);
            Controls.Add(cmbNereye);
            Controls.Add(label3);
            Controls.Add(nudMesafeKm);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(dgvGuzergahlar);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "AdminGuzergahYonetimiFormu";
            Text = "Güzergah Yönetimi";
            Load += AdminGuzergahYonetimiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)nudMesafeKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGuzergahlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1, label2, label3;
        private ComboBox cmbNereden, cmbNereye;
        private NumericUpDown nudMesafeKm;
        private Button btnEkle, btnSil;
        private DataGridView dgvGuzergahlar;
        private Button btnGuncelle;
    }
}
