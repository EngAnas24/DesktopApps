using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminKayitFormu : Form
    {
        string ConnectionString =
                   "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminKayitFormu()
        {
            InitializeComponent();
        }

        private void AdminKayitFormu_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string query = "SELECT FirmaId, FirmaAdi FROM Firmalar";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                cmbSirketAdi.DisplayMember = "FirmaAdi";
                cmbSirketAdi.ValueMember = "FirmaId";
                cmbSirketAdi.DataSource = dt;
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtSifreTekrar.Text.Trim();
            string telefonNo = txtbTelefon.Text.Trim();

            if (cmbSirketAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir firma seçiniz.");
                return;
            }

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

            int sirketId = Convert.ToInt32(cmbSirketAdi.SelectedValue);

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string kontrol = "SELECT COUNT(*) FROM Adminler WHERE KullaniciAdi=@kadi";
                SqlCommand kontrolCmd = new SqlCommand(kontrol, con);
                kontrolCmd.Parameters.AddWithValue("@kadi", kadi);

                if ((int)kontrolCmd.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Bu admin kullanıcı adı zaten mevcut!");
                    return;
                }

                string insert = @"INSERT INTO Adminler
                          (AdSoyad, KullaniciAdi, Sifre, FirmaId,Telefon)
                          VALUES (@ad, @kadi, @sifre, @fid,@siTelefon)";

                SqlCommand cmd = new SqlCommand(insert, con);
                cmd.Parameters.AddWithValue("@ad", adSoyad);
                cmd.Parameters.AddWithValue("@kadi", kadi);
                cmd.Parameters.AddWithValue("@sifre", sifre);
                cmd.Parameters.AddWithValue("@fid", sirketId);
                cmd.Parameters.AddWithValue("@siTelefon", telefonNo);


                cmd.ExecuteNonQuery();

                MessageBox.Show("Admin başarıyla kaydedildi!");
                this.Close();

                AdminGirisFormu adminGirisFormu = new AdminGirisFormu();
                adminGirisFormu.ShowDialog();
            }
        }

        private void lnklbGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminGirisFormu adminGiris = new AdminGirisFormu();
            adminGiris.ShowDialog();
        }

    }
}
