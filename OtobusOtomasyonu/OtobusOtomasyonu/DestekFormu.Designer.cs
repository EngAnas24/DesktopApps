namespace OtobusOtomasyonu
{
    partial class DestekFormu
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
            txtAdSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtTc = new TextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(120, 9);
            label1.Name = "label1";
            label1.Size = new Size(234, 30);
            label1.TabIndex = 0;
            label1.Text = "Destek Talebi Gönder";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(30, 60);
            label2.Name = "label2";
            label2.Size = new Size(70, 17);
            label2.TabIndex = 1;
            label2.Text = "Ad Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(30, 100);
            label3.Name = "label3";
            label3.Size = new Size(58, 17);
            label3.TabIndex = 2;
            label3.Text = "Telefon:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(30, 140);
            label4.Name = "label4";
            label4.Size = new Size(72, 17);
            label4.TabIndex = 3;
            label4.Text = "TC Kimlik:";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(120, 57);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(250, 23);
            txtAdSoyad.TabIndex = 4;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(120, 97);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(250, 23);
            txtTelefon.TabIndex = 5;
            // 
            // txtTc
            // 
            txtTc.Location = new Point(120, 137);
            txtTc.Name = "txtTc";
            txtTc.Size = new Size(250, 23);
            txtTc.TabIndex = 6;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(30, 180);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(340, 100);
            txtMesaj.TabIndex = 7;
            // 
            // btnGonder
            // 
            btnGonder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGonder.Location = new Point(140, 300);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(120, 35);
            btnGonder.TabIndex = 8;
            btnGonder.Text = "Gönder";
            btnGonder.Click += btnGonder_Click;
            // 
            // DestekFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(420, 360);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(txtAdSoyad);
            Controls.Add(txtTelefon);
            Controls.Add(txtTc);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Name = "DestekFormu";
            Text = "Destek";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private TextBox txtTc;
        private TextBox txtMesaj;
        private Button btnGonder;
    }
}
