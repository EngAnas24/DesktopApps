using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using OtobusOtomasyonu;
using System.Data.SqlClient;

namespace OtogarOtomasyonu
{
    public partial class KaydOl : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public KaydOl()
        {
            InitializeComponent();
        }

        public static string ConnectionString =
          "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAd.Text.Trim();
            string kadi = txtKullancıAdı.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtTkrarSifre.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            if (adSoyad == "" || kadi == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string kontrolQuery = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kadi";
                SqlCommand kontrolCmd = new SqlCommand(kontrolQuery, con);
                kontrolCmd.Parameters.AddWithValue("@kadi", kadi);

                int varMi = (int)kontrolCmd.ExecuteScalar();
                if (varMi > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut!");
                    return;
                }

                string insertQuery = @"INSERT INTO Kullanicilar
                                       (AdSoyad, KullaniciAdi, Sifre , Telefon)
                                       VALUES (@ad, @kadi, @sifre, @Telefon)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@ad", adSoyad);
                cmd.Parameters.AddWithValue("@kadi", kadi);
                cmd.Parameters.AddWithValue("@sifre", sifre);
                cmd.Parameters.AddWithValue("@Telefon", telefon);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.");
                this.Close();
            }
        }

        private void barAnaSayfa_ItemClick(object sender, ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void barbtnBiletAL_ItemClick(object sender, ItemClickEventArgs e)
        {
            BiletAlFormu biletAlFormu = new BiletAlFormu();
            biletAlFormu.Show();
            this.Hide();

        }

        private void barbtnGiris_ItemClick(object sender, ItemClickEventArgs e)
        {
            Giris giris = new Giris();
            giris.Show();
            this.Hide();

        }

        private void barbtnAdminGiris_ItemClick(object sender, ItemClickEventArgs e)
        {
            AdminGirisi adminGirisi = new AdminGirisi();
            adminGirisi.Show();
            this.Hide();

        }


    }
}