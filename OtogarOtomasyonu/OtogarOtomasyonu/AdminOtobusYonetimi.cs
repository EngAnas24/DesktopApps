using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using OtobusOtomasyonu;

namespace OtogarOtomasyonu
{
    public partial class AdminOtobusYonetimi : XtraForm
    {
        string cs = @"Server=DESKTOP-SPO32LR\SQLEXPRESS;
                      Database=OtogarOtomasyonuDB;
                      Trusted_Connection=True;
                      TrustServerCertificate=True;";

        private readonly int FirmaId;

        public AdminOtobusYonetimi(int firmaId)
        {
            InitializeComponent();
            FirmaId = firmaId;
        }


        private void AdminOtobusYonetimi_Load(object sender, EventArgs e)
        {
            OtobuslariGetir();
        }


        void OtobuslariGetir()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"SELECT OtobusId, Plaka, KoltukSayisi
                                   FROM Otobusler
                                   WHERE FirmaId = @firmaId";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@firmaId", FirmaId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    otobuslerGirdcontrol.DataSource = dt;

                    // Id gizle
                    KullancigridView2.Columns["OtobusId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Otobüsler yüklenirken hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text) ||
                string.IsNullOrWhiteSpace(txtKoltukSaysi.Text))
            {
                XtraMessageBox.Show(
                    "Plaka ve koltuk sayısı boş olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"INSERT INTO Otobusler
                                   (Plaka, KoltukSayisi, FirmaId)
                                   VALUES
                                   (@plaka, @koltuk, @firmaId)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text);
                        cmd.Parameters.AddWithValue("@koltuk", Convert.ToInt32(txtKoltukSaysi.Text));
                        cmd.Parameters.AddWithValue("@firmaId", FirmaId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                XtraMessageBox.Show(
                    "Otobüs başarıyla eklendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Temizle();
                OtobuslariGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Ekleme sırasında hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lblotobusId.Text))
            {
                XtraMessageBox.Show(
                    "Lütfen güncellenecek otobüsü seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"UPDATE Otobusler
                                   SET Plaka = @plaka,
                                       KoltukSayisi = @koltuk
                                   WHERE OtobusId = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text);
                        cmd.Parameters.AddWithValue("@koltuk", Convert.ToInt32(txtKoltukSaysi.Text));
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(lblotobusId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                XtraMessageBox.Show(
                    "Otobüs başarıyla güncellendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Temizle();
                OtobuslariGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Güncelleme sırasında hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (KullancigridView2.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show(
                    "Lütfen silinecek otobüsü seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(
                KullancigridView2.GetFocusedRowCellValue("OtobusId"));

            if (XtraMessageBox.Show(
                "Seçili otobüsü silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd =
                        new SqlCommand("DELETE FROM Otobusler WHERE OtobusId=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                XtraMessageBox.Show(
                    "Otobüs silindi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Temizle();
                OtobuslariGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Silme sırasında hata oluştu.\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        void Temizle()
        {
            txtPlaka.Text = "";
            txtKoltukSaysi.Text = "";
            lblotobusId.Text = "";
        }

        private void KullancigridView2_FocusedRowChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0)
                return;

            lblotobusId.Text =
                KullancigridView2.GetFocusedRowCellValue("OtobusId")?.ToString();

            txtPlaka.Text =
                KullancigridView2.GetFocusedRowCellValue("Plaka")?.ToString();

            txtKoltukSaysi.Text =
                KullancigridView2.GetFocusedRowCellValue("KoltukSayisi")?.ToString();
        }

        private void barbtnAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            this.Hide();
            anaSayfa.Show();
        }

        private void barbtnBilet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            this.Hide();
            biletAl.Show();

        }

        private void barbtnGuzahgar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGozargahYonetimi adminGozargah = new AdminGozargahYonetimi(FirmaId);
            this.Hide();
            adminGozargah.Show();
        }

        private void barbtnSeferler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminSeferlerYonetimi adminSeferler = new AdminSeferlerYonetimi(FirmaId);
            this.Hide();
            adminSeferler.Show();
        }
    }
}
