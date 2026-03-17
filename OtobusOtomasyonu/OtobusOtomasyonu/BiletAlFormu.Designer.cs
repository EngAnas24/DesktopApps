namespace OtobusOtomasyonu
{
    partial class BiletAlFormu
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
            cmbNereden = new ComboBox();
            cmbNereye = new ComboBox();
            dtpTarih = new DateTimePicker();
            btnAra = new Button();
            cmbSeferler = new ComboBox();
            flpKoltuklar = new FlowLayoutPanel();
            txtAdSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtTc = new TextBox();
            btnBiletAl = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // cmbNereden
            // 
            cmbNereden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereden.Location = new Point(25, 46);
            cmbNereden.Name = "cmbNereden";
            cmbNereden.Size = new Size(158, 23);
            cmbNereden.TabIndex = 7;
            // 
            // cmbNereye
            // 
            cmbNereye.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereye.Location = new Point(200, 46);
            cmbNereye.Name = "cmbNereye";
            cmbNereye.Size = new Size(158, 23);
            cmbNereye.TabIndex = 8;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(375, 46);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(176, 23);
            dtpTarih.TabIndex = 9;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(568, 44);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(88, 26);
            btnAra.TabIndex = 10;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // cmbSeferler
            // 
            cmbSeferler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeferler.Location = new Point(26, 109);
            cmbSeferler.Name = "cmbSeferler";
            cmbSeferler.Size = new Size(630, 23);
            cmbSeferler.TabIndex = 11;
            cmbSeferler.SelectedIndexChanged += cmbSeferler_SelectedIndexChanged;
            // 
            // flpKoltuklar
            // 
            flpKoltuklar.BackColor = Color.White;
            flpKoltuklar.BorderStyle = BorderStyle.FixedSingle;
            flpKoltuklar.Location = new Point(26, 150);
            flpKoltuklar.Name = "flpKoltuklar";
            flpKoltuklar.Size = new Size(350, 244);
            flpKoltuklar.TabIndex = 12;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(423, 192);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(237, 23);
            txtAdSoyad.TabIndex = 13;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(423, 248);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(237, 23);
            txtTelefon.TabIndex = 14;
            // 
            // txtTc
            // 
            txtTc.Location = new Point(423, 301);
            txtTc.Name = "txtTc";
            txtTc.Size = new Size(237, 23);
            txtTc.TabIndex = 15;
            // 
            // btnBiletAl
            // 
            btnBiletAl.Location = new Point(423, 342);
            btnBiletAl.Name = "btnBiletAl";
            btnBiletAl.Size = new Size(236, 33);
            btnBiletAl.TabIndex = 16;
            btnBiletAl.Text = "Bilet Al";
            btnBiletAl.UseVisualStyleBackColor = true;
            btnBiletAl.Click += btnBiletAl_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 19);
            label1.Name = "label1";
            label1.Size = new Size(88, 22);
            label1.TabIndex = 0;
            label1.Text = "Nereden";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(201, 19);
            label2.Name = "label2";
            label2.Size = new Size(88, 22);
            label2.TabIndex = 1;
            label2.Text = "Nereye";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(376, 19);
            label3.Name = "label3";
            label3.Size = new Size(88, 22);
            label3.TabIndex = 2;
            label3.Text = "Tarih";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(26, 84);
            label4.Name = "label4";
            label4.Size = new Size(88, 22);
            label4.TabIndex = 3;
            label4.Text = "Seferler";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(423, 167);
            label5.Name = "label5";
            label5.Size = new Size(88, 22);
            label5.TabIndex = 4;
            label5.Text = "Ad Soyad";
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(423, 223);
            label6.Name = "label6";
            label6.Size = new Size(88, 22);
            label6.TabIndex = 5;
            label6.Text = "Telefon";
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(423, 276);
            label7.Name = "label7";
            label7.Size = new Size(88, 22);
            label7.TabIndex = 6;
            label7.Text = "TC Kimlik No";
            // 
            // BiletAlFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(700, 422);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(cmbNereden);
            Controls.Add(cmbNereye);
            Controls.Add(dtpTarih);
            Controls.Add(btnAra);
            Controls.Add(cmbSeferler);
            Controls.Add(flpKoltuklar);
            Controls.Add(txtAdSoyad);
            Controls.Add(txtTelefon);
            Controls.Add(txtTc);
            Controls.Add(btnBiletAl);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "BiletAlFormu";
            Text = "Bilet Al";
            Load += BiletAlFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbNereden;
        private System.Windows.Forms.ComboBox cmbNereye;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.ComboBox cmbSeferler;
        private System.Windows.Forms.FlowLayoutPanel flpKoltuklar;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Button btnBiletAl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}
