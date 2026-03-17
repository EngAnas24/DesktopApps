using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class KayitOlFormu : Form
    {
        public static string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";
        public KayitOlFormu()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtSifreTekrar.Text.Trim();
            string telefon = txtbTelephonNo.Text.Trim();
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lnklbGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            KullanciGirisFormu kullanciGiris = new KullanciGirisFormu();
            kullanciGiris.ShowDialog();
        }
    }
}
