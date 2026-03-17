using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace OtobusOtomasyonu_
{
    partial class AdminGirisFormu : Form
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
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            lnklblKayitOl = new LinkLabel();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(150, 30);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(199, 45);
            lblBaslik.TabIndex = 5;
            lblBaslik.Text = "Admin Girişi";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Yu Gothic UI", 14F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.White;
            lblKullaniciAdi.Location = new Point(40, 120);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(119, 25);
            lblKullaniciAdi.TabIndex = 4;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Yu Gothic UI", 14F, FontStyle.Bold);
            lblSifre.ForeColor = Color.White;
            lblSifre.Location = new Point(100, 170);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(54, 25);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(180, 125);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(220, 23);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(180, 175);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(220, 23);
            txtSifre.TabIndex = 1;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.White;
            btnGiris.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnGiris.ForeColor = Color.FromArgb(255, 128, 0);
            btnGiris.Location = new Point(220, 230);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(100, 40);
            btnGiris.TabIndex = 0;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // lnklblKayitOl
            // 
            lnklblKayitOl.AutoSize = true;
            lnklblKayitOl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklblKayitOl.LinkColor = Color.White;
            lnklblKayitOl.Location = new Point(448, 9);
            lnklblKayitOl.Name = "lnklblKayitOl";
            lnklblKayitOl.Size = new Size(70, 21);
            lnklblKayitOl.TabIndex = 6;
            lnklblKayitOl.TabStop = true;
            lnklblKayitOl.Text = "Kayıt Ol";
            lnklblKayitOl.LinkClicked += lnklblGiriş_LinkClicked;
            // 
            // AdminGirisFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(527, 330);
            Controls.Add(lnklblKayitOl);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "AdminGirisFormu";
            Text = "Admin Giriş";
        //Load += AdminGirisFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private Label lblSifre;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;
        private LinkLabel lnklblKayitOl;
    }
}
