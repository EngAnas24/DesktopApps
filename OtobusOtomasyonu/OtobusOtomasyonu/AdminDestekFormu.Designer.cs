namespace OtobusOtomasyonu
{
    partial class AdminDestekFormu : Form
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
            dgvMesajlar = new DataGridView();
            label2 = new Label();
            txtTcAra = new TextBox();
            btnAra = new Button();
            dgvBilet = new DataGridView();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMesajlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBilet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(184, 30);
            label1.TabIndex = 0;
            label1.Text = "Destek Mesajları";
            // 
            // dgvMesajlar
            // 
            dgvMesajlar.BackgroundColor = Color.White;
            dgvMesajlar.Location = new Point(12, 45);
            dgvMesajlar.Name = "dgvMesajlar";
            dgvMesajlar.ReadOnly = true;
            dgvMesajlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMesajlar.Size = new Size(760, 180);
            dgvMesajlar.TabIndex = 1;
            dgvMesajlar.CellClick += dgvMesajlar_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 240);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 2;
            label2.Text = "TC ile Bilet Ara:";
            // 
            // txtTcAra
            // 
            txtTcAra.Location = new Point(120, 237);
            txtTcAra.Name = "txtTcAra";
            txtTcAra.Size = new Size(180, 23);
            txtTcAra.TabIndex = 3;
            // 
            // btnAra
            // 
            btnAra.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAra.Location = new Point(310, 235);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(90, 27);
            btnAra.TabIndex = 4;
            btnAra.Text = "Ara";
            btnAra.Click += btnAra_Click;
            // 
            // dgvBilet
            // 
            dgvBilet.BackgroundColor = Color.White;
            dgvBilet.Location = new Point(12, 270);
            dgvBilet.Name = "dgvBilet";
            dgvBilet.ReadOnly = true;
            dgvBilet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBilet.Size = new Size(760, 150);
            dgvBilet.TabIndex = 5;
            dgvBilet.SelectionChanged += dgvBilet_SelectionChanged;
            // 
            // btnIptal
            // 
            btnIptal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnIptal.Location = new Point(640, 430);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(130, 35);
            btnIptal.TabIndex = 6;
            btnIptal.Text = "Bileti İptal Et";
            btnIptal.Click += btnIptal_Click;
            // 
            // AdminDestekFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(784, 481);
            Controls.Add(label1);
            Controls.Add(dgvMesajlar);
            Controls.Add(label2);
            Controls.Add(txtTcAra);
            Controls.Add(btnAra);
            Controls.Add(dgvBilet);
            Controls.Add(btnIptal);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "AdminDestekFormu";
            Text = "Admin Destek Yönetimi";
            Load += AdminDestekFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMesajlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBilet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvMesajlar;
        private Label label2;
        private TextBox txtTcAra;
        private Button btnAra;
        private DataGridView dgvBilet;
        private Button btnIptal;
    }
}
