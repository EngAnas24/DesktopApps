using System;
using DevExpress.XtraGrid.Views.Base;

namespace OtogarOtomasyonu
{
    partial class AdminOtobusYonetimi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminOtobusYonetimi));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            this.barbtnBiletAL = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnGiris = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnAdminGiris = new DevExpress.XtraBars.BarButtonItem();
            this.barbtnKaydOl = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroup5 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.barbtnAnaSayfa = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroup6 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.barbtnBilet = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroup7 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.barbtnGuzahgar = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroup8 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.barbtnSeferler = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem3 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem4 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem5 = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonControl2 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.barButtonItem6 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem7 = new DevExpress.XtraBars.BarButtonItem();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtKoltukSaysi = new DevExpress.XtraEditors.TextEdit();
            this.txtPlaka = new DevExpress.XtraEditors.TextEdit();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.otobuslerGirdcontrol = new DevExpress.XtraGrid.GridControl();
            this.KullancigridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.lblotobusId = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKoltukSaysi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPlaka.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otobuslerGirdcontrol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KullancigridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // barbtnBiletAL
            // 
            this.barbtnBiletAL.Caption = "Bilet AL";
            this.barbtnBiletAL.Id = 4;
            this.barbtnBiletAL.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnBiletAL.ImageOptions.Image")));
            this.barbtnBiletAL.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnBiletAL.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnBiletAL.Name = "barbtnBiletAL";
            // 
            // barbtnGiris
            // 
            this.barbtnGiris.Caption = "Giriş";
            this.barbtnGiris.Id = 5;
            this.barbtnGiris.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnGiris.ImageOptions.Image")));
            this.barbtnGiris.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnGiris.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnGiris.Name = "barbtnGiris";
            // 
            // barbtnAdminGiris
            // 
            this.barbtnAdminGiris.Caption = "Admin Giriş";
            this.barbtnAdminGiris.Id = 6;
            this.barbtnAdminGiris.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnAdminGiris.ImageOptions.Image")));
            this.barbtnAdminGiris.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnAdminGiris.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnAdminGiris.Name = "barbtnAdminGiris";
            // 
            // barbtnKaydOl
            // 
            this.barbtnKaydOl.Caption = "Kayd Ol";
            this.barbtnKaydOl.Id = 7;
            this.barbtnKaydOl.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnKaydOl.ImageOptions.Image")));
            this.barbtnKaydOl.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barbtnKaydOl.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnKaydOl.Name = "barbtnKaydOl";
            // 
            // ribbonPageGroup5
            // 
            this.ribbonPageGroup5.Name = "ribbonPageGroup5";
            // 
            // ribbonPageGroup4
            // 
            this.ribbonPageGroup4.Name = "ribbonPageGroup4";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            toolTipTitleItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            superToolTip1.Items.Add(toolTipTitleItem1);
            this.ribbonPageGroup2.SuperTip = superToolTip1;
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
            // ribbonPageGroup6
            // 
            this.ribbonPageGroup6.ItemLinks.Add(this.barbtnBilet);
            this.ribbonPageGroup6.Name = "ribbonPageGroup6";
            toolTipTitleItem2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            superToolTip2.Items.Add(toolTipTitleItem2);
            this.ribbonPageGroup6.SuperTip = superToolTip2;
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
            // ribbonPageGroup7
            // 
            this.ribbonPageGroup7.ItemLinks.Add(this.barbtnGuzahgar);
            this.ribbonPageGroup7.Name = "ribbonPageGroup7";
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
            // ribbonPageGroup8
            // 
            this.ribbonPageGroup8.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ribbonPageGroup8.ImageOptions.Image")));
            this.ribbonPageGroup8.ItemLinks.Add(this.barbtnSeferler);
            this.ribbonPageGroup8.Name = "ribbonPageGroup8";
            // 
            // barbtnSeferler
            // 
            this.barbtnSeferler.Caption = "Seferler Yonetimi";
            this.barbtnSeferler.Id = 9;
            this.barbtnSeferler.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barbtnSeferler.ImageOptions.Image")));
            this.barbtnSeferler.ItemAppearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.barbtnSeferler.ItemAppearance.Normal.Options.UseFont = true;
            this.barbtnSeferler.Name = "barbtnSeferler";
            this.barbtnSeferler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barbtnSeferler_ItemClick);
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
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(108, 159);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(171, 25);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Otobus Bilgileri Ekle";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(18, 222);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(86, 21);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Koltuk sayısı";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(18, 275);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(37, 21);
            this.labelControl3.TabIndex = 3;
            this.labelControl3.Text = "Plaka";
            // 
            // txtKoltukSaysi
            // 
            this.txtKoltukSaysi.Location = new System.Drawing.Point(126, 224);
            this.txtKoltukSaysi.MenuManager = this.ribbonControl2;
            this.txtKoltukSaysi.Name = "txtKoltukSaysi";
            this.txtKoltukSaysi.Size = new System.Drawing.Size(182, 20);
            this.txtKoltukSaysi.TabIndex = 4;
            // 
            // txtPlaka
            // 
            this.txtPlaka.Location = new System.Drawing.Point(126, 278);
            this.txtPlaka.MenuManager = this.ribbonControl2;
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(182, 20);
            this.txtPlaka.TabIndex = 5;
            // 
            // gridControl1
            // 
            this.gridControl1.Location = new System.Drawing.Point(592, 230);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.ribbonControl2;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(8, 8);
            this.gridControl1.TabIndex = 6;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.Name = "sqlDataSource1";
            // 
            // otobuslerGirdcontrol
            // 
            this.otobuslerGirdcontrol.Location = new System.Drawing.Point(358, 185);
            this.otobuslerGirdcontrol.MainView = this.KullancigridView2;
            this.otobuslerGirdcontrol.MenuManager = this.ribbonControl2;
            this.otobuslerGirdcontrol.Name = "otobuslerGirdcontrol";
            this.otobuslerGirdcontrol.Size = new System.Drawing.Size(414, 344);
            this.otobuslerGirdcontrol.TabIndex = 7;
            this.otobuslerGirdcontrol.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.KullancigridView2});
            // 
            // KullancigridView2
            // 
            this.KullancigridView2.GridControl = this.otobuslerGirdcontrol;
            this.KullancigridView2.Name = "KullancigridView2";
            this.KullancigridView2.OptionsView.ShowGroupPanel = false;
            this.KullancigridView2.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.KullancigridView2_FocusedRowChanged);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(262, 333);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(57, 26);
            this.simpleButton1.TabIndex = 8;
            this.simpleButton1.Text = "Ekle";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(167, 333);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(89, 26);
            this.simpleButton2.TabIndex = 9;
            this.simpleButton2.Text = "Güncelle";
            this.simpleButton2.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSil.ImageOptions.Image")));
            this.btnSil.Location = new System.Drawing.Point(104, 333);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(57, 26);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click_1);
            // 
            // lblotobusId
            // 
            this.lblotobusId.AutoSize = true;
            this.lblotobusId.Location = new System.Drawing.Point(308, 396);
            this.lblotobusId.Name = "lblotobusId";
            this.lblotobusId.Size = new System.Drawing.Size(0, 13);
            this.lblotobusId.TabIndex = 12;
            // 
            // AdminOtobusYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 541);
            this.Controls.Add(this.lblotobusId);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.otobuslerGirdcontrol);
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.txtPlaka);
            this.Controls.Add(this.txtKoltukSaysi);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.ribbonControl2);
            this.Name = "AdminOtobusYonetimi";
            this.Text = "AdminOtobusYonetimi";
            this.Load += new System.EventHandler(this.AdminOtobusYonetimi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKoltukSaysi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPlaka.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otobuslerGirdcontrol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KullancigridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion
        private DevExpress.XtraBars.BarButtonItem barbtnBiletAL;
        private DevExpress.XtraBars.BarButtonItem barbtnGiris;
        private DevExpress.XtraBars.BarButtonItem barbtnAdminGiris;
        private DevExpress.XtraBars.BarButtonItem barbtnKaydOl;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup5;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarButtonItem barbtnAnaSayfa;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup6;
        private DevExpress.XtraBars.BarButtonItem barbtnBilet;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup7;
        private DevExpress.XtraBars.BarButtonItem barbtnGuzahgar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup8;
        private DevExpress.XtraBars.BarButtonItem barbtnSeferler;
        private DevExpress.XtraBars.BarButtonItem barButtonItem3;
        private DevExpress.XtraBars.BarButtonItem barButtonItem4;
        private DevExpress.XtraBars.BarButtonItem barButtonItem5;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtKoltukSaysi;
        private DevExpress.XtraEditors.TextEdit txtPlaka;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
        private DevExpress.XtraGrid.GridControl otobuslerGirdcontrol;
        private DevExpress.XtraGrid.Views.Grid.GridView KullancigridView2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraBars.BarButtonItem barButtonItem6;
        private DevExpress.XtraBars.BarButtonItem barButtonItem7;
        private System.Windows.Forms.Label lblotobusId;
    }
}