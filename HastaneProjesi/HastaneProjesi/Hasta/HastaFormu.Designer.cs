namespace HastaneProjesi
{
    partial class HastaForm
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
            txtEkle = new Button();
            HastaAdı = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtYas = new TextBox();
            cmbCinsiyet = new ComboBox();
            dgvHastalar = new DataGridView();
            Guncelme = new Button();
            btnSil = new Button();
            lblId = new Label();
            cmbMahalle = new ComboBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).BeginInit();
            SuspendLayout();
            // 
            // txtEkle
            // 
            txtEkle.Location = new Point(22, 335);
            txtEkle.Name = "txtEkle";
            txtEkle.Size = new Size(75, 23);
            txtEkle.TabIndex = 0;
            txtEkle.Text = "kayd et";
            txtEkle.UseVisualStyleBackColor = true;
            txtEkle.UseWaitCursor = true;
            txtEkle.Click += btnEkle_Click;
            // 
            // HastaAdı
            // 
            HastaAdı.AutoSize = true;
            HastaAdı.Location = new Point(12, 60);
            HastaAdı.Name = "HastaAdı";
            HastaAdı.Size = new Size(22, 15);
            HastaAdı.TabIndex = 1;
            HastaAdı.Text = "Ad";
            HastaAdı.UseWaitCursor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 174);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 2;
            label1.Text = "Yaş";
            label1.UseWaitCursor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Soyad";
            label2.UseWaitCursor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(2, 233);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 4;
            label3.Text = "Cinsiyet";
            label3.UseWaitCursor = true;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(70, 57);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(172, 23);
            txtAd.TabIndex = 5;
            txtAd.UseWaitCursor = true;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(70, 113);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(172, 23);
            txtSoyad.TabIndex = 6;
            txtSoyad.UseWaitCursor = true;
            // 
            // txtYas
            // 
            txtYas.Location = new Point(70, 171);
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(172, 23);
            txtYas.TabIndex = 7;
            txtYas.UseWaitCursor = true;
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.FormattingEnabled = true;
            cmbCinsiyet.Location = new Point(70, 230);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Size = new Size(172, 23);
            cmbCinsiyet.TabIndex = 8;
            cmbCinsiyet.UseWaitCursor = true;
            // 
            // dgvHastalar
            // 
            dgvHastalar.BackgroundColor = SystemColors.ButtonHighlight;
            dgvHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHastalar.Location = new Point(335, 46);
            dgvHastalar.Name = "dgvHastalar";
            dgvHastalar.Size = new Size(458, 261);
            dgvHastalar.TabIndex = 9;
            dgvHastalar.UseWaitCursor = true;
            dgvHastalar.CellContentClick += dgvHastalar_CellContentClick;
            // 
            // Guncelme
            // 
            Guncelme.Location = new Point(114, 335);
            Guncelme.Name = "Guncelme";
            Guncelme.Size = new Size(75, 23);
            Guncelme.TabIndex = 10;
            Guncelme.Text = "Gücele";
            Guncelme.UseVisualStyleBackColor = true;
            Guncelme.UseWaitCursor = true;
            Guncelme.Click += Guncelme_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(205, 335);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 11;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.UseWaitCursor = true;
            btnSil.Click += btnSil_Click;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(97, 83);
            lblId.Name = "lblId";
            lblId.Size = new Size(0, 15);
            lblId.TabIndex = 12;
            lblId.UseWaitCursor = true;
            lblId.Visible = false;
            // 
            // cmbMahalle
            // 
            cmbMahalle.FormattingEnabled = true;
            cmbMahalle.Location = new Point(70, 284);
            cmbMahalle.Name = "cmbMahalle";
            cmbMahalle.Size = new Size(172, 23);
            cmbMahalle.TabIndex = 14;
            cmbMahalle.UseWaitCursor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(2, 292);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 13;
            label4.Text = "Mahalle";
            label4.UseWaitCursor = true;
            // 
            // HastaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(822, 413);
            Controls.Add(cmbMahalle);
            Controls.Add(label4);
            Controls.Add(lblId);
            Controls.Add(btnSil);
            Controls.Add(Guncelme);
            Controls.Add(dgvHastalar);
            Controls.Add(cmbCinsiyet);
            Controls.Add(txtYas);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(HastaAdı);
            Controls.Add(txtEkle);
            Name = "HastaForm";
            Text = "HastaForm";
            UseWaitCursor = true;
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button txtEkle;
        private Label HastaAdı;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtYas;
        private ComboBox cmbCinsiyet;
        private DataGridView dgvHastalar;
        private Button Guncelme;
        private Button btnSil;
        private Label lblId;
        private ComboBox cmbMahalle;
        private Label label4;
    }
}
