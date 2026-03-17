using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminGirisFormu : Form
    {

        string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminGirisFormu()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (kadi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre giriniz!");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string query = @"SELECT AdminId, FirmaId 
                                 FROM Adminler
                                 WHERE KullaniciAdi=@kadi AND Sifre=@sifre";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kadi", kadi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int adminId = Convert.ToInt32(dr["AdminId"]);
                    int sirketId = Convert.ToInt32(dr["FirmaId"]);

                    MessageBox.Show("Giriş başarılı!");


                    this.Hide();
                    AdminSeferYonetimiFormu adminSefer = new AdminSeferYonetimiFormu(sirketId);
                    adminSefer.Show();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                }
            }
        }

        private void lnklblGiriş_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminKayitFormu adminKayit = new AdminKayitFormu();
            this.Hide();
            adminKayit.Show();
        }

    }
}
