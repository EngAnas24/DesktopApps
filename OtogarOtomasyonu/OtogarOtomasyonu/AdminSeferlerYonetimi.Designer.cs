using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OtobusOtomasyonu
{
    partial class AdminSeferlerYonetimi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private LabelControl labelControl1;
        private LabelControl labelControl2;
        private LabelControl labelControl3;
        private LabelControl labelControl4;
        private DateEdit dtpKalkis;
        private SpinEdit nudUcret;

        private SimpleButton btnEkle;
        private SimpleButton btnSil;
        private SimpleButton btnGuncelle;

        private GridControl gridControlSeferler;
        private GridView gridViewSeferler;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSeferlerYonetimi));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.dtpKalkis = new DevExpress.XtraEditors.DateEdit();
            this.nudUcret = new DevExpress.XtraEditors.SpinEdit();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.gridControlSeferler = new DevExpress.XtraGrid.GridControl();
            this.gridViewSeferler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.ribbonControl2 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.barbtnAnaSayfa = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnBilet = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem3 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem4 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem5 = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnGuzahgar = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnSeferler = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem6 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem7 = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup6 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup7 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup8 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.cmbGuzergah = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbOtobus = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpKalkis.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpKalkis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUcret.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlSeferler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSeferler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGuzergah.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbOtobus.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(24, 179);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(56, 17);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Güzergah";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(24, 219);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(43, 17);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Otobüs";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(24, 259);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(80, 17);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Kalkış Zamanı";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(24, 299);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(31, 17);
            this.labelControl4.TabIndex = 3;
            this.labelControl4.Text = "Ücret";
            // 
            // dtpKalkis
            // 
            this.dtpKalkis.EditValue = new System.DateTime(2025, 12, 29, 0, 0, 0, 0);
            this.dtpKalkis.Location = new System.Drawing.Point(144, 259);
            this.dtpKalkis.Name = "dtpKalkis";
            this.dtpKalkis.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dtpKalkis.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpKalkis.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dtpKalkis.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpKalkis.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            this.dtpKalkis.Size = new System.Drawing.Size(239, 20);
            this.dtpKalkis.TabIndex = 6;
            // 
            // nudUcret
            // 
            this.nudUcret.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudUcret.Location = new System.Drawing.Point(144, 299);
            this.nudUcret.Name = "nudUcret";
            this.nudUcret.Properties.MaxValue = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudUcret.Size = new System.Drawing.Size(239, 20);
            this.nudUcret.TabIndex = 7;
            // 
            // btnEkle
            // 
            this.btnEkle.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnEkle.Appearance.Options.UseFont = true;
            this.btnEkle.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnEkle.ImageOptions.Image")));
            this.btnEkle.Location = new System.Drawing.Point(146, 338);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 8;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click_1);
            // 
            // btnSil
            // 
            this.btnSil.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSil.ImageOptions.Image")));
            this.btnSil.Location = new System.Drawing.Point(227, 338);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click_1);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.btnGuncelle.Appearance.Options.UseFont = true;
            this.btnGuncelle.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuncelle.ImageOptions.Image")));
            this.btnGuncelle.Location = new System.Drawing.Point(308, 338);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click_1);
            // 
            // gridControlSeferler
            // 
            this.gridControlSeferler.Location = new System.Drawing.Point(455, 168);
            this.gridControlSeferler.MainView = this.gridViewSeferler;
            this.gridControlSeferler.Name = "gridControlSeferler";
            this.gridControlSeferler.Size = new System.Drawing.Size(333, 368);
            this.gridControlSeferler.TabIndex = 11;
            this.gridControlSeferler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewSeferler});
            this.gridControlSeferler.FocusedViewChanged += new DevExpress.XtraGrid.ViewFocusEventHandler(this.gridControlSeferler_FocusedViewChanged);
            // 
            // gridViewSeferler
            // 
            this.gridViewSeferler.GridControl = this.gridControlSeferler;
            this.gridViewSeferler.Name = "gridViewSeferler";
            this.gridViewSeferler.OptionsBehavior.Editable = false;
            this.gridViewSeferler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridViewSeferler_FocusedRowChanged);
            // 
            // ribbonControl2
            // 
            this.ribbonControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ribbonControl2.ExpandCollapseItem.Id = 0;
            this.ribbonControl2.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl2.ExpandCollapseItem,
            this.barbtnAnaSayfa,
            this.barbtnBilet,
            this.barButtonItem3,
            this.barButtonItem4,
            this.barButtonItem5,
            this.barbtnGuzahgar,
            this.barbtnSeferler,
            this.barButtonItem6,
            this.barButtonItem7});
            this.ribbonControl2.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl2.MaxItemId = 17;
            this.ribbonControl2.Name = "ribbonControl2";
            this.ribbonControl2.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl2.Size = new System.Drawing.Size(800, 141);
            // 
            // barbtnAnaSayfa
            // 
            this.barbtnAnaSayfa.Caption = "  Ana Syafa";
            this.barbtnAnaSayfa.Id = 3;
            this.barbtnAnaSayfa.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnAnaSayfa.ImageOptions.Image")));
            this.barbtnAnaSayfa.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnAnaSayfa.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnAnaSayfa.Name = "barbtnAnaSayfa";
            this.barbtnAnaSayfa.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barbtnAnaSayfa_ItemClick);
            // 
            // barbtnBilet
            // 
            this.barbtnBilet.Caption = "Bilet AL";
            this.barbtnBilet.Id = 4;
            this.barbtnBilet.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnBilet.ImageOptions.Image")));
            this.barbtnBilet.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnBilet.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnBilet.Name = "barbtnBilet";
            this.barbtnBilet.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barbtnBilet_ItemClick);
            // 
            // barButtonItem3
            // 
            this.barButtonItem3.Caption = "Giriş";
            this.barButtonItem3.Id = 5;
            this.barButtonItem3.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem3.ImageOptions.Image")));
            this.barButtonItem3.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barButtonItem3.ItemAppearance.Normal.Options.UseFont = true;
            this.barButtonItem3.Name = "barButtonItem3";
            // 
            // barButtonItem4
            // 
            this.barButtonItem4.Caption = "Admin Giriş";
            this.barButtonItem4.Id = 6;
            this.barButtonItem4.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem4.ImageOptions.Image")));
            this.barButtonItem4.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barButtonItem4.ItemAppearance.Normal.Options.UseFont = true;
            this.barButtonItem4.Name = "barButtonItem4";
            // 
            // barButtonItem5
            // 
            this.barButtonItem5.Caption = "Kayd Ol";
            this.barButtonItem5.Id = 7;
            this.barButtonItem5.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem5.ImageOptions.Image")));
            this.barButtonItem5.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barButtonItem5.ItemAppearance.Normal.Options.UseFont = true;
            this.barButtonItem5.Name = "barButtonItem5";
            // 
            // barbtnGuzahgar
            // 
            this.barbtnGuzahgar.Caption = "Guzahgar Yönetimi";
            this.barbtnGuzahgar.Id = 8;
            this.barbtnGuzahgar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnGuzahgar.ImageOptions.Image")));
            this.barbtnGuzahgar.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnGuzahgar.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnGuzahgar.Name = "barbtnGuzahgar";
            this.barbtnGuzahgar.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barbtnGuzahgar_ItemClick);
            // 
            // barbtnSeferler
            // 
            this.barbtnSeferler.Caption = "Otobüsler Yönetimi";
            this.barbtnSeferler.Id = 9;
            this.barbtnSeferler.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnSeferler.ImageOptions.Image")));
            this.barbtnSeferler.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.barbtnSeferler.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnSeferler.Name = "barbtnSeferler";
            this.barbtnSeferler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barbtnOtobusler_ItemClick);
            // 
            // barButtonItem6
            // 
            this.barButtonItem6.Caption = "Test";
            this.barButtonItem6.Id = 10;
            this.barButtonItem6.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem6.ImageOptions.Image")));
            this.barButtonItem6.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonItem6.ImageOptions.LargeImage")));
            this.barButtonItem6.Name = "barButtonItem6";
            // 
            // barButtonItem7
            // 
            this.barButtonItem7.Caption = "up";
            this.barButtonItem7.Id = 11;
            this.barButtonItem7.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem7.ImageOptions.Image")));
            this.barButtonItem7.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barButtonItem7.ItemAppearance.Normal.Options.UseFont = true;
            this.barButtonItem7.Name = "barButtonItem7";
            this.barButtonItem7.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup3,
            this.ribbonPageGroup6,
            this.ribbonPageGroup7,
            this.ribbonPageGroup8});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Otogar";
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ribbonPageGroup3.ImageOptions.Image")));
            this.ribbonPageGroup3.ImageOptions.ImageIndex = 2;
            this.ribbonPageGroup3.ItemLinks.Add(this.barbtnAnaSayfa);
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            // 
            // ribbonPageGroup6
            // 
            this.ribbonPageGroup6.ItemLinks.Add(this.barbtnBilet);
            this.ribbonPageGroup6.Name = "ribbonPageGroup6";
            toolTipTitleItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            superToolTip1.Items.Add(toolTipTitleItem1);
            this.ribbonPageGroup6.SuperTip = superToolTip1;
            // 
            // ribbonPageGroup7
            // 
            this.ribbonPageGroup7.ItemLinks.Add(this.barbtnGuzahgar);
            this.ribbonPageGroup7.Name = "ribbonPageGroup7";
            // 
            // ribbonPageGroup8
            // 
            this.ribbonPageGroup8.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ribbonPageGroup8.ImageOptions.Image")));
            this.ribbonPageGroup8.ItemLinks.Add(this.barbtnSeferler);
            this.ribbonPageGroup8.Name = "ribbonPageGroup8";
            // 
            // cmbGuzergah
            // 
            this.cmbGuzergah.Location = new System.Drawing.Point(144, 179);
            this.cmbGuzergah.MenuManager = this.ribbonControl2;
            this.cmbGuzergah.Name = "cmbGuzergah";
            this.cmbGuzergah.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbGuzergah.Properties.NullText = "";
            this.cmbGuzergah.Size = new System.Drawing.Size(239, 20);
            this.cmbGuzergah.TabIndex = 12;
            // 
            // cmbOtobus
            // 
            this.cmbOtobus.Location = new System.Drawing.Point(144, 219);
            this.cmbOtobus.MenuManager = this.ribbonControl2;
            this.cmbOtobus.Name = "cmbOtobus";
            this.cmbOtobus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbOtobus.Properties.NullText = "";
            this.cmbOtobus.Size = new System.Drawing.Size(239, 20);
            this.cmbOtobus.TabIndex = 13;
            // 
            // AdminSeferlerYonetimi
            // 
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.cmbOtobus);
            this.Controls.Add(this.cmbGuzergah);
            this.Controls.Add(this.ribbonControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.dtpKalkis);
            this.Controls.Add(this.nudUcret);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.gridControlSeferler);
            this.Name = "AdminSeferlerYonetimi";
            this.Text = "Sefer Yönetimi";
            this.Load += new System.EventHandler(this.AdminSeferlerYonetimi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtpKalkis.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpKalkis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUcret.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlSeferler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSeferler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGuzergah.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbOtobus.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl2;
        private DevExpress.XtraBars.BarButtonItem barbtnAnaSayfa;
        private DevExpress.XtraBars.BarButtonItem barbtnBilet;
        private DevExpress.XtraBars.BarButtonItem barButtonItem3;
        private DevExpress.XtraBars.BarButtonItem barButtonItem4;
        private DevExpress.XtraBars.BarButtonItem barButtonItem5;
        private DevExpress.XtraBars.BarButtonItem barbtnGuzahgar;
        private DevExpress.XtraBars.BarButtonItem barbtnSeferler;
        private DevExpress.XtraBars.BarButtonItem barButtonItem6;
        private DevExpress.XtraBars.BarButtonItem barButtonItem7;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup6;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup7;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup8;
        private LookUpEdit cmbGuzergah;
        private LookUpEdit cmbOtobus;
    }
}
