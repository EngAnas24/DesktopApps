using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    partial class BiletAlFormu
    {
        private DevExpress.XtraEditors.DateEdit dtpTarih;
        private DevExpress.XtraEditors.SimpleButton btnAra;
        private DevExpress.XtraEditors.PanelControl pnlKoltuklar;
        private DevExpress.XtraEditors.TextEdit txtAdSoyad;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.TextEdit txtTc;
        private DevExpress.XtraEditors.SimpleButton btnBiletAl;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.LabelControl label2;
        private DevExpress.XtraEditors.LabelControl label3;
        private DevExpress.XtraEditors.LabelControl label4;
        private DevExpress.XtraEditors.LabelControl label5;
        private DevExpress.XtraEditors.LabelControl label6;
        private DevExpress.XtraEditors.LabelControl label7;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BiletAlFormu));
            this.dtpTarih = new DevExpress.XtraEditors.DateEdit();
            this.btnAra = new DevExpress.XtraEditors.SimpleButton();
            this.pnlKoltuklar = new DevExpress.XtraEditors.PanelControl();
            this.txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
            this.txtTc = new DevExpress.XtraEditors.TextEdit();
            this.btnBiletAl = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new DevExpress.XtraEditors.LabelControl();
            this.label2 = new DevExpress.XtraEditors.LabelControl();
            this.label3 = new DevExpress.XtraEditors.LabelControl();
            this.label4 = new DevExpress.XtraEditors.LabelControl();
            this.label5 = new DevExpress.XtraEditors.LabelControl();
            this.label6 = new DevExpress.XtraEditors.LabelControl();
            this.label7 = new DevExpress.XtraEditors.LabelControl();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.cmbSeferler = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbNereden = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbNereye = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTarih.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTarih.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKoltuklar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSeferler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbNereden.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbNereye.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpTarih
            // 
            this.dtpTarih.EditValue = new System.DateTime(2025, 12, 29, 0, 0, 0, 0);
            this.dtpTarih.Location = new System.Drawing.Point(375, 46);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(176, 20);
            this.dtpTarih.TabIndex = 2;
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(568, 44);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(88, 26);
            this.btnAra.TabIndex = 3;
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // pnlKoltuklar
            // 
            this.pnlKoltuklar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.pnlKoltuklar.Location = new System.Drawing.Point(26, 157);
            this.pnlKoltuklar.Name = "pnlKoltuklar";
            this.pnlKoltuklar.Size = new System.Drawing.Size(350, 285);
            this.pnlKoltuklar.TabIndex = 5;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(419, 218);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Properties.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdSoyad.Properties.Appearance.Options.UseFont = true;
            this.txtAdSoyad.Size = new System.Drawing.Size(237, 24);
            this.txtAdSoyad.TabIndex = 6;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(419, 274);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Properties.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelefon.Properties.Appearance.Options.UseFont = true;
            this.txtTelefon.Size = new System.Drawing.Size(237, 24);
            this.txtTelefon.TabIndex = 7;
            // 
            // txtTc
            // 
            this.txtTc.Location = new System.Drawing.Point(419, 327);
            this.txtTc.Name = "txtTc";
            this.txtTc.Properties.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTc.Properties.Appearance.Options.UseFont = true;
            this.txtTc.Size = new System.Drawing.Size(237, 24);
            this.txtTc.TabIndex = 8;
            // 
            // btnBiletAl
            // 
            this.btnBiletAl.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBiletAl.ImageOptions.Image")));
            this.btnBiletAl.Location = new System.Drawing.Point(419, 369);
            this.btnBiletAl.Name = "btnBiletAl";
            this.btnBiletAl.Size = new System.Drawing.Size(236, 33);
            this.btnBiletAl.TabIndex = 9;
            this.btnBiletAl.Text = "Bilet Al";
            this.btnBiletAl.Click += new System.EventHandler(this.btnBiletAl_Click);
            // 
            // label1
            // 
            this.label1.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Appearance.Options.UseFont = true;
            this.label1.Location = new System.Drawing.Point(26, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nereden";
            // 
            // label2
            // 
            this.label2.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Appearance.Options.UseFont = true;
            this.label2.Location = new System.Drawing.Point(201, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Nereye";
            // 
            // label3
            // 
            this.label3.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Appearance.Options.UseFont = true;
            this.label3.Location = new System.Drawing.Point(376, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = "Tarih";
            // 
            // label4
            // 
            this.label4.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Appearance.Options.UseFont = true;
            this.label4.Location = new System.Drawing.Point(26, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Seferler";
            // 
            // label5
            // 
            this.label5.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Appearance.Options.UseFont = true;
            this.label5.Location = new System.Drawing.Point(419, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 17);
            this.label5.TabIndex = 14;
            this.label5.Text = "Ad Soyad";
            // 
            // label6
            // 
            this.label6.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Appearance.Options.UseFont = true;
            this.label6.Location = new System.Drawing.Point(419, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 17);
            this.label6.TabIndex = 15;
            this.label6.Text = "Telefon";
            // 
            // label7
            // 
            this.label7.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Appearance.Options.UseFont = true;
            this.label7.Location = new System.Drawing.Point(419, 302);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 17);
            this.label7.TabIndex = 16;
            this.label7.Text = "TC Kimlik No";
            // 
            // btnClose
            // 
            this.btnClose.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.ImageOptions.Image")));
            this.btnClose.Location = new System.Drawing.Point(419, 409);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(236, 33);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.Close_Click);
            // 
            // cmbSeferler
            // 
            this.cmbSeferler.Location = new System.Drawing.Point(25, 107);
            this.cmbSeferler.Name = "cmbSeferler";
            this.cmbSeferler.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSeferler.Properties.NullText = "";
            this.cmbSeferler.Size = new System.Drawing.Size(631, 20);
            this.cmbSeferler.TabIndex = 18;
            this.cmbSeferler.EditValueChanged += new System.EventHandler(this.cmbSeferler_EditValueChanged);
            // 
            // cmbNereden
            // 
            this.cmbNereden.Location = new System.Drawing.Point(25, 41);
            this.cmbNereden.Name = "cmbNereden";
            this.cmbNereden.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbNereden.Properties.NullText = "";
            this.cmbNereden.Size = new System.Drawing.Size(148, 20);
            this.cmbNereden.TabIndex = 19;
            // 
            // cmbNereye
            // 
            this.cmbNereye.Location = new System.Drawing.Point(179, 41);
            this.cmbNereye.Name = "cmbNereye";
            this.cmbNereye.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbNereye.Properties.NullText = "";
            this.cmbNereye.Size = new System.Drawing.Size(148, 20);
            this.cmbNereye.TabIndex = 20;
            // 
            // BiletAlFormu
            // 
            this.ClientSize = new System.Drawing.Size(663, 448);
            this.Controls.Add(this.cmbNereye);
            this.Controls.Add(this.cmbNereden);
            this.Controls.Add(this.cmbSeferler);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.pnlKoltuklar);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.btnBiletAl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Name = "BiletAlFormu";
            this.Text = "Bilet Al";
            this.Load += new System.EventHandler(this.BiletAlFormu_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dtpTarih.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTarih.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKoltuklar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSeferler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbNereden.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbNereye.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.LookUpEdit cmbSeferler;
        private DevExpress.XtraEditors.LookUpEdit cmbNereden;
        private DevExpress.XtraEditors.LookUpEdit cmbNereye;
    }
}
