namespace OtobusOtomasyonu_
{
    partial class AdminKayitFormu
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
            lblBaslik = new Label();
            lblAdSoyad = new Label();
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            lblSifreTekrar = new Label();
            lblSirketAdi = new Label();
            lblKoltuk = new Label();
            txtAdSoyad = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            txtKoltukSayisi = new TextBox();
            btnKayitOl = new Button();
            cmbSirketAdi = new ComboBox();
            lnklblKaydOl2 = new LinkLabel();
            txtbTelefon = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Yu Gothic UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(130, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(284, 41);
            lblBaslik.TabIndex = 13;
            lblBaslik.Text = "Admin & Şirket Kayıt";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblAdSoyad.ForeColor = Color.White;
            lblAdSoyad.Location = new Point(16, 84);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(80, 21);
            lblAdSoyad.TabIndex = 12;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.White;
            lblKullaniciAdi.Location = new Point(16, 122);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(102, 21);
            lblKullaniciAdi.TabIndex = 11;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblSifre.ForeColor = Color.White;
            lblSifre.Location = new Point(16, 160);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(46, 21);
            lblSifre.TabIndex = 10;
            lblSifre.Text = "Şifre";
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblSifreTekrar.ForeColor = Color.White;
            lblSifreTekrar.Location = new Point(16, 200);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(94, 21);
            lblSifreTekrar.TabIndex = 9;
            lblSifreTekrar.Text = "Şifre Tekrar";
            // 
            // lblSirketAdi
            // 
            lblSirketAdi.AutoSize = true;
            lblSirketAdi.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblSirketAdi.ForeColor = Color.White;
            lblSirketAdi.Location = new Point(12, 240);
            lblSirketAdi.Name = "lblSirketAdi";
            lblSirketAdi.Size = new Size(84, 21);
            lblSirketAdi.TabIndex = 8;
            lblSirketAdi.Text = "Şirket Adı";
            // 
            // lblKoltuk
            // 
            lblKoltuk.AutoSize = true;
            lblKoltuk.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
            lblKoltuk.ForeColor = Color.White;
            lblKoltuk.Location = new Point(12, 282);
            lblKoltuk.Name = "lblKoltuk";
            lblKoltuk.Size = new Size(0, 21);
            lblKoltuk.TabIndex = 7;
            lblKoltuk.Visible = false;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(160, 82);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(230, 23);
            txtAdSoyad.TabIndex = 6;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(160, 123);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(230, 23);
            txtKullaniciAdi.TabIndex = 5;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(160, 164);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(230, 23);
            txtSifre.TabIndex = 4;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(160, 205);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.PasswordChar = '*';
            txtSifreTekrar.Size = new Size(230, 23);
            txtSifreTekrar.TabIndex = 3;
            // 
            // txtKoltukSayisi
            // 
            txtKoltukSayisi.Location = new Point(160, 287);
            txtKoltukSayisi.Name = "txtKoltukSayisi";
            txtKoltukSayisi.Size = new Size(230, 23);
            txtKoltukSayisi.TabIndex = 1;
            txtKoltukSayisi.Visible = false;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.White;
            btnKayitOl.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKayitOl.ForeColor = Color.FromArgb(255, 128, 0);
            btnKayitOl.Location = new Point(216, 336);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(120, 40);
            btnKayitOl.TabIndex = 0;
            btnKayitOl.Text = "Kayd et";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // cmbSirketAdi
            // 
            cmbSirketAdi.FormattingEnabled = true;
            cmbSirketAdi.Location = new Point(160, 246);
            cmbSirketAdi.Name = "cmbSirketAdi";
            cmbSirketAdi.Size = new Size(230, 23);
            cmbSirketAdi.TabIndex = 14;
            // 
            // lnklblKaydOl2
            // 
            lnklblKaydOl2.AutoSize = true;
            lnklblKaydOl2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklblKaydOl2.LinkColor = Color.White;
            lnklblKaydOl2.Location = new Point(481, 15);
            lnklblKaydOl2.Name = "lnklblKaydOl2";
            lnklblKaydOl2.Size = new Size(89, 25);
            lnklblKaydOl2.TabIndex = 17;
            lnklblKaydOl2.TabStop = true;
            lnklblKaydOl2.Text = "Giriş Yap";
            lnklblKaydOl2.LinkClicked += lnklbGirisYap_LinkClicked;
            // 
            // txtbTelefon
            // 
            txtbTelefon.Location = new Point(160, 287);
            txtbTelefon.Name = "txtbTelefon";
            txtbTelefon.Size = new Size(230, 23);
            txtbTelefon.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 289);
            label1.Name = "label1";
            label1.Size = new Size(90, 21);
            label1.TabIndex = 19;
            label1.Text = "Telefon No";
            // 
            // AdminKayitFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(574, 406);
            Controls.Add(label1);
            Controls.Add(txtbTelefon);
            Controls.Add(lnklblKaydOl2);
            Controls.Add(cmbSirketAdi);
            Controls.Add(btnKayitOl);
            Controls.Add(txtKoltukSayisi);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblKoltuk);
            Controls.Add(lblSirketAdi);
            Controls.Add(lblSifreTekrar);
            Controls.Add(lblSifre);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAdSoyad);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "AdminKayitFormu";
            Text = "Admin Kayıt";
            Load += AdminKayitFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik, lblAdSoyad, lblKullaniciAdi, lblSifre, lblSifreTekrar, lblSirketAdi, lblKoltuk;
        private TextBox txtAdSoyad, txtKullaniciAdi, txtSifre, txtSifreTekrar, txtKoltukSayisi;
        private Button btnKayitOl;
        private ComboBox cmbSirketAdi;
        private LinkLabel lnklblKaydOl2;
        private TextBox txtbTelefon;
        private Label label1;
    }
}
