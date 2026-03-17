using System.Windows.Forms;
using System.Xml.Linq;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

namespace OtobusOtomasyonu_
{
    partial class KayitOlFormu : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtAdSoyad = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            btnKayitOl = new Button();
            txtbTelephonNo = new TextBox();
            label6 = new Label();
            lnklbGirisYap = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Yu Gothic UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(180, 20);
            label1.Name = "label1";
            label1.Size = new Size(135, 45);
            label1.TabIndex = 0;
            label1.Text = "Kayıt Ol";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Yu Gothic UI", 14F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(20, 92);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 1;
            label2.Text = "Ad Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Yu Gothic UI", 14F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 135);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 2;
            label3.Text = "Kullanıcı Adı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Yu Gothic UI", 14F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(20, 173);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 3;
            label4.Text = "Şifre";
       //     label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Yu Gothic UI", 14F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(20, 221);
            label5.Name = "label5";
            label5.Size = new Size(111, 25);
            label5.TabIndex = 4;
            label5.Text = "Şifre Tekrar";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(160, 92);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(230, 23);
            txtAdSoyad.TabIndex = 5;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(160, 135);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(230, 23);
            txtKullaniciAdi.TabIndex = 6;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(160, 178);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(230, 23);
            txtSifre.TabIndex = 7;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(160, 221);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.PasswordChar = '*';
            txtSifreTekrar.Size = new Size(230, 23);
            txtSifreTekrar.TabIndex = 8;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.White;
            btnKayitOl.Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold);
            btnKayitOl.ForeColor = Color.FromArgb(255, 128, 0);
            btnKayitOl.Location = new Point(216, 309);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(120, 40);
            btnKayitOl.TabIndex = 9;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // txtbTelephonNo
            // 
            txtbTelephonNo.Location = new Point(160, 264);
            txtbTelephonNo.Name = "txtbTelephonNo";
            txtbTelephonNo.PasswordChar = '*';
            txtbTelephonNo.Size = new Size(230, 23);
            txtbTelephonNo.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new System.Drawing.Font("Yu Gothic UI", 14F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(20, 265);
            label6.Name = "label6";
            label6.Size = new Size(105, 25);
            label6.TabIndex = 10;
            label6.Text = "Telefon No";
            // 
            // lnklbGirisYap
            // 
            lnklbGirisYap.AutoSize = true;
            lnklbGirisYap.Font = new System.Drawing.Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklbGirisYap.LinkColor = Color.White;
            lnklbGirisYap.Location = new Point(424, 9);
            lnklbGirisYap.Name = "lnklbGirisYap";
            lnklbGirisYap.Size = new Size(89, 25);
            lnklbGirisYap.TabIndex = 16;
            lnklbGirisYap.TabStop = true;
            lnklbGirisYap.Text = "Giriş Yap";
        //    lnklbGirisYap.LinkClicked += lnklbGirisYap_LinkClicked;
            // 
            // KayitOlFormu
            // 
            AccessibleName = "";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(514, 415);
            Controls.Add(lnklbGirisYap);
            Controls.Add(txtbTelephonNo);
            Controls.Add(label6);
            Controls.Add(btnKayitOl);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtAdSoyad);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "KayitOlFormu";
            Text = "Kayıt Ol";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtAdSoyad;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private Button btnKayitOl;
        private TextBox txtbTelephonNo;
        private Label label6;
        private LinkLabel lnklbGirisYap;
    }
}
