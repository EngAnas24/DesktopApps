using System;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using OtobusOtomasyonu;

namespace OtogarOtomasyonu
{
    public partial class AdminGirisi : XtraForm
    {
        string cs = @"Server=DESKTOP-SPO32LR\SQLEXPRESS;
                      Database=OtogarOtomasyonuDB;
                      Trusted_Connection=True;
                      TrustServerCertificate=True;";

        public AdminGirisi()
        {
            InitializeComponent();
        }

        private void AdminGirisi_Load(object sender, EventArgs e)
        {
            txtSifre.Properties.UseSystemPasswordChar = true;
        }


        private void btnGır_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullancıAdı.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                XtraMessageBox.Show(
                    "Kullanıcı adı ve şifre boş olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"
            SELECT FirmaId
            FROM Adminler
            WHERE KullaniciAdi = @kadi AND Sifre = @sifre";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@kadi", txtKullancıAdı.Text);
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);

                        con.Open();
                        object result = cmd.ExecuteScalar();
                        con.Close();

                        if (result != null)
                        {
                            int firmaId = Convert.ToInt32(result);

                            XtraMessageBox.Show(
                                "Giriş başarılı.",
                                "Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            AdminOtobusYonetimi frm =
                                new AdminOtobusYonetimi(firmaId);

                            frm.Show();
                            this.Hide(); // login kapanır
                        }
                        else
                        {
                            XtraMessageBox.Show(
                                "Kullanıcı adı veya şifre yanlış.",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Giriş sırasında hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            // Şu an gerek yok
        }

        private void barAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void barbtnBiletAL_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            biletAl.Show();
            this.Hide();
        }

        private void barbtnGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Giris giris = new Giris();
            giris.Show();
            this.Hide();
        }

        private void barbtnAdminGiris_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGirisi adminGirisi = new AdminGirisi(); 
            adminGirisi.Show();
            this.Hide();
        }

        private void barbtnKaydOl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            KaydOl kaydOl = new KaydOl();
            this.Hide();
            kaydOl.Show();
        }
    }
}
