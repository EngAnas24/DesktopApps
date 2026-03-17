
namespace OtobusOtomasyonu_
{
    partial class KullanciGirisFormu : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtbKullanciAdi = new TextBox();
            txtbSifre = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnGir = new Button();
            lnklblKaydOl = new LinkLabel();
            lnklblKaydOl2 = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(169, 20);
            label1.Name = "label1";
            label1.Size = new Size(219, 45);
            label1.TabIndex = 0;
            label1.Text = "Kullancı Girişi";
            // 
            // txtbKullanciAdi
            // 
            txtbKullanciAdi.Location = new Point(154, 116);
            txtbKullanciAdi.Name = "txtbKullanciAdi";
            txtbKullanciAdi.Size = new Size(234, 23);
            txtbKullanciAdi.TabIndex = 1;
            // 
            // txtbSifre
            // 
            txtbSifre.Location = new Point(154, 183);
            txtbSifre.Name = "txtbSifre";
            txtbSifre.Size = new Size(234, 23);
            txtbSifre.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(4, 105);
            label2.Name = "label2";
            label2.Size = new Size(144, 32);
            label2.TabIndex = 3;
            label2.Text = "Kullancı Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(33, 174);
            label3.Name = "label3";
            label3.Size = new Size(66, 32);
            label3.TabIndex = 4;
            label3.Text = "Şifre";
            // 
            // btnGir
            // 
            btnGir.BackColor = Color.FromArgb(224, 224, 224);
            btnGir.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGir.ForeColor = Color.FromArgb(255, 128, 0);
            btnGir.Location = new Point(234, 229);
            btnGir.Name = "btnGir";
            btnGir.Size = new Size(80, 38);
            btnGir.TabIndex = 5;
            btnGir.Text = "Gir";
            btnGir.UseVisualStyleBackColor = false;
            btnGir.Click += btnGir_Click;
            // 
            // lnklblKaydOl
            // 
            lnklblKaydOl.AutoSize = true;
            lnklblKaydOl.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklblKaydOl.LinkColor = Color.White;
            lnklblKaydOl.Location = new Point(222, 287);
            lnklblKaydOl.Name = "lnklblKaydOl";
            lnklblKaydOl.Size = new Size(104, 32);
            lnklblKaydOl.TabIndex = 6;
            lnklblKaydOl.TabStop = true;
            lnklblKaydOl.Text = "Kayıt Ol";
            lnklblKaydOl.LinkClicked += lnklblKaydOl_LinkClicked;
            // 
            // lnklblKaydOl2
            // 
            lnklblKaydOl2.AutoSize = true;
            lnklblKaydOl2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklblKaydOl2.LinkColor = Color.White;
            lnklblKaydOl2.Location = new Point(461, 9);
            lnklblKaydOl2.Name = "lnklblKaydOl2";
            lnklblKaydOl2.Size = new Size(80, 25);
            lnklblKaydOl2.TabIndex = 7;
            lnklblKaydOl2.TabStop = true;
            lnklblKaydOl2.Text = "Kayıt Ol";
         //   lnklblKaydOl2.LinkClicked += lnklblKaydOl2_LinkClicked;
            // 
            // KullanciGirisFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(551, 350);
            Controls.Add(lnklblKaydOl2);
            Controls.Add(lnklblKaydOl);
            Controls.Add(btnGir);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtbSifre);
            Controls.Add(txtbKullanciAdi);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "KullanciGirisFormu";
            Text = "Kullancı Giriş";
            ResumeLayout(false);
            PerformLayout();
        }

        private void lnklblGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Show();
        }

        #endregion

        private Label label1;
        private TextBox txtbKullanciAdi;
        private TextBox txtbSifre;
        private Label label2;
        private Label label3;
        private Button btnGir;
        private LinkLabel lnklblKaydOl;
        private LinkLabel lnklblKaydOl2;
    }
}
