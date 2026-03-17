using OtobusOtomasyonu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OtogarOtomasyonu
{
    public partial class Giris : Form
    {

        public static string ConnectionString =
         "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public Giris()
        {
            InitializeComponent();
        }


        private void btnGir_Click(object sender, EventArgs e)
        {
            string kadi = txtKullancıAdı.Text.Trim();
            string sifre = txtSıfre.Text.Trim();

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

        private void bbtnKaydOl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            KaydOl kaydOl = new KaydOl();
            kaydOl.Show();
            this.Hide();

        }

        private void bbtnAdminGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGirisi adminGirisi = new AdminGirisi();
            adminGirisi.ShowDialog();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Giris giris = new Giris();
            giris.Show();
            this.Hide();


        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAlFormu = new BiletAlFormu();
            biletAlFormu.Show();
            this.Hide();

        }


        private void bbtnAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }
    }
}
