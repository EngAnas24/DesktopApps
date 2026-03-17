
using DevExpress.XtraEditors;
using OtobusOtomasyonu;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtogarOtomasyonu
    {
        public partial class AnaSayfa : DevExpress.XtraBars.Ribbon.RibbonForm
        {
            private readonly string baglanti = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

            public AnaSayfa()
            {
                InitializeComponent();
            }

            private void AnaSayfa_Load(object sender, EventArgs e)
            {
                SehirleriYukle();
                dtpTarih.EditValue = DateTime.Today;
                dtpTarih.Properties.MinValue = DateTime.Today;
            }

            private void SehirleriYukle()
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(baglanti))
                    {
                        SqlDataAdapter da = new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        SetupLookUp(cmbNereden, dt.Copy(), "SehirAdi", "SehirId");
                        SetupLookUp(cmbNereye, dt, "SehirAdi", "SehirId");
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Şehirler yüklenirken hata oluştu: " + ex.Message);
                }
            }

            private void SetupLookUp(LookUpEdit lookup, DataTable dt, string display, string value)
            {
                lookup.Properties.DataSource = dt;
                lookup.Properties.DisplayMember = display;
                lookup.Properties.ValueMember = value;
                lookup.EditValue = null;
            }

            private void btnAra_Click(object sender, EventArgs e)
            {
                // التأكد من المدخلات
                if (cmbNereden.EditValue == null || cmbNereye.EditValue == null || dtpTarih.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int n1 = Convert.ToInt32(cmbNereden.EditValue);
                int n2 = Convert.ToInt32(cmbNereye.EditValue);
                DateTime t = Convert.ToDateTime(dtpTarih.EditValue).Date;

                SeferleriYukle(n1, n2, t);
            }

            private void SeferleriYukle(int neredenId, int nereyeId, DateTime tarih)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(baglanti))
                    {
                        // استعلام لجلب الرحلات المتاحة بناءً على الفلاتر
                        string sql = @"
                        SELECT s.SeferId AS [Sefer No],
                               c1.SehirAdi AS [Kalkış],
                               c2.SehirAdi AS [Varış],
                               s.KalkisZamani AS [Zaman],
                               s.Ucret AS [Fiyat],
                               o.Plaka AS [Otobüs],
                               o.KoltukSayisi AS [Kapasite]
                        FROM Seferler s
                        INNER JOIN Guzergahlar g ON s.GuzergahId = g.GuzergahId
                        INNER JOIN Sehirler c1 ON g.CikisSehirId = c1.SehirId
                        INNER JOIN Sehirler c2 ON g.VarisSehirId = c2.SehirId
                        INNER JOIN Otobusler o ON s.OtobusId = o.OtobusId
                        WHERE g.CikisSehirId = @n1 
                          AND g.VarisSehirId = @n2
                          AND CAST(s.KalkisZamani AS DATE) = @t";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@n1", neredenId);
                        cmd.Parameters.AddWithValue("@n2", nereyeId);
                        cmd.Parameters.Add("@t", SqlDbType.Date).Value = tarih;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // ربط البيانات بالـ VGridControl
                        vgSeferler.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            XtraMessageBox.Show("Aradığınız kriterlere uygun sefer bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Seferler getirilirken hata oluştu: " + ex.Message);
                }
            }

     

    private void bbtnAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void bbtnBiletAL_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            biletAl.Show();
            this.Hide();

        }

        private void bbtnGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Giris giris = new Giris();
            giris.Show();
            this.Hide();


        }

        private void bbtnAdminGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGirisi admin = new AdminGirisi();
            admin.Show();
            this.Hide();

        }

        private void bbtnKaydOl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            KaydOl kaydOl = new KaydOl();
            kaydOl.Show();
            this.Hide();

        }

        private void bbtnAdminKaydOl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminKaydOl adminKaydOl = new AdminKaydOl();
            adminKaydOl.Show();
            this.Hide();

        }
    }
}
