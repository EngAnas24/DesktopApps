using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using OtobusOtomasyonu;

namespace OtogarOtomasyonu
{
    public partial class AdminKaydOl : XtraForm
    {
        string cs = @"Server=DESKTOP-SPO32LR\SQLEXPRESS;
                      Database=OtogarOtomasyonuDB;
                      Trusted_Connection=True;
                      TrustServerCertificate=True;";

        public AdminKaydOl()
        {
            InitializeComponent();
            this.Load += AdminKaydOl_Load;
        }

        private void AdminKaydOl_Load(object sender, EventArgs e)
        {
            FirmalariGetir();

            txtSıfre.Properties.UseSystemPasswordChar = true;
            txtTkrarSİfre.Properties.UseSystemPasswordChar = true;
        }


        void FirmalariGetir()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT FirmaId, FirmaAdi FROM Firmalar", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSirket.Properties.DataSource = dt;
                    cmbSirket.Properties.DisplayMember = "FirmaAdi";
                    cmbSirket.Properties.ValueMember = "FirmaId";
                    cmbSirket.Properties.NullText = "Şirket seçiniz";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Şirketler yüklenirken hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void cmbSirket_EditValueChanged(object sender, EventArgs e)
        {
            if (cmbSirket.EditValue == null) return;

            int firmaId = Convert.ToInt32(cmbSirket.EditValue);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // VALIDATION
            if (string.IsNullOrWhiteSpace(txtKullancıAdı.Text) ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSıfre.Text) ||
                string.IsNullOrWhiteSpace(txtTkrarSİfre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                cmbSirket.EditValue == null)
            {
                XtraMessageBox.Show(
                    "Lütfen tüm alanları doldurun.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtSıfre.Text != txtTkrarSİfre.Text)
            {
                XtraMessageBox.Show(
                    "Şifreler uyuşmuyor.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"
                    INSERT INTO Adminler
                    (KullaniciAdi,Sifre, AdSoyad, Telefon, FirmaId)
                    VALUES
                    (@KullaniciAdi, @Sifre, @AdSoyad, @Telefon, @FirmaId)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullancıAdı.Text);
                        cmd.Parameters.AddWithValue("@Sifre", txtSıfre.Text);
                        cmd.Parameters.AddWithValue("@AdSoyad", txtAd.Text);
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
                        cmd.Parameters.AddWithValue("@FirmaId",
                            Convert.ToInt32(cmbSirket.EditValue));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                XtraMessageBox.Show(
                    "Kayıt başarıyla oluşturuldu.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Temizle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Kayıt sırasında hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        void Temizle()
        {
            txtKullancıAdı.Text = "";
            txtAd.Text = "";
            txtSıfre.Text = "";
            txtTkrarSİfre.Text = "";
            txtTelefon.Text = "";
            cmbSirket.EditValue = null;
        }

        private void barbtnKaydOl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            KaydOl kaydOl = new KaydOl();
            kaydOl.Show();
            this.Hide();
        }

        private void barbtnAdminGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGirisi adminGirisi = new AdminGirisi();
            adminGirisi.Show();
            this.Hide();

        }

        private void barbtnGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Giris giris = new Giris();
            giris.Show();
            this.Hide();

        }

        private void barbtnBiletAL_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            biletAl.Show();
            this.Hide();

        }

        private void barAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();

        }
    }
}
