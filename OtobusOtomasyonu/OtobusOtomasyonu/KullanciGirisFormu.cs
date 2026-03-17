using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class KullanciGirisFormu : Form
    {
        public static string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";
        public KullanciGirisFormu()
        {
            InitializeComponent();
        }

        private void btnGir_Click(object sender, EventArgs e)
        {
            string kadi = txtbKullanciAdi.Text.Trim();
            string sifre = txtbSifre.Text.Trim();

            if (kadi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT KullaniciId, AdSoyad 
                                 FROM Kullanicilar 
                                 WHERE KullaniciAdi = @kadi AND Sifre = @sifre";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kadi", kadi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int kullaniciId = Convert.ToInt32(dr["KullaniciId"]);
                    string adSoyad = dr["AdSoyad"].ToString();

                    MessageBox.Show($"Hoşgeldiniz {adSoyad}");
                    BiletAlFormu biletAl = new BiletAlFormu();
                    this.Hide();
                    biletAl.Show();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                }
            }
        }
        private void lnklblKaydOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            KayitOlFormu frm = new KayitOlFormu();
            frm.ShowDialog();
        }
        public void lnklblKaydOl2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            KayitOlFormu frm = new KayitOlFormu();
            frm.ShowDialog();
        }
    }
}
