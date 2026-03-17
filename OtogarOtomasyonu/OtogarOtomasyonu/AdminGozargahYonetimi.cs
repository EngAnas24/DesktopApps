using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using OtobusOtomasyonu;

namespace OtogarOtomasyonu
{
    public partial class AdminGozargahYonetimi : XtraForm
    {
        int _firmaId;
        int _seciliGuzergahId = -1;

        string cs =
            @"Server=DESKTOP-SPO32LR\SQLEXPRESS;
              Database=OtogarOtomasyonuDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public AdminGozargahYonetimi(int firmaId)
        {
            InitializeComponent();
            _firmaId = firmaId;
        }

        private void AdminGozargahrYonetimi_Load(object sender, EventArgs e)
        {
            if (_firmaId <= 0)
            {
                XtraMessageBox.Show("Firma bilgisi alınamadı.");
                Close();
                return;
            }

            SehirleriYukle();
            GuzergahlariYukle();
        }


        void SehirleriYukle()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                lookUpEdit1.Properties.DataSource = dt.Copy();
                lookUpEdit1.Properties.DisplayMember = "SehirAdi";
                lookUpEdit1.Properties.ValueMember = "SehirId";
                lookUpEdit1.EditValue = null;

                lookUpEdit2.Properties.DataSource = dt;
                lookUpEdit2.Properties.DisplayMember = "SehirAdi";
                lookUpEdit2.Properties.ValueMember = "SehirId";
                lookUpEdit2.EditValue = null;
            }
        }


        void GuzergahlariYukle()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string q = @"
                    SELECT g.GuzergahId,
                           g.CikisSehirId,
                           g.VarisSehirId,
                           s1.SehirAdi AS Nereden,
                           s2.SehirAdi AS Nereye,
                           g.MesafeKm
                    FROM Guzergahlar g
                    JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                    JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                    WHERE g.FirmaId = @fid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@fid", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                Mesafe.DataSource = dt;

                KullancigridView2.Columns["GuzergahId"].Visible = false;
                KullancigridView2.Columns["CikisSehirId"].Visible = false;
                KullancigridView2.Columns["VarisSehirId"].Visible = false;
            }
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            if (lookUpEdit1.EditValue == null || lookUpEdit2.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            if (lookUpEdit1.EditValue.Equals(lookUpEdit2.EditValue))
            {
                XtraMessageBox.Show("Nereden ve Nereye aynı olamaz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string q = @"INSERT INTO Guzergahlar
                             (FirmaId, CikisSehirId, VarisSehirId, MesafeKm)
                             VALUES (@fid,@n1,@n2,@km)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@fid", _firmaId);
                cmd.Parameters.AddWithValue("@n1", lookUpEdit1.EditValue);
                cmd.Parameters.AddWithValue("@n2", lookUpEdit2.EditValue);
                cmd.Parameters.AddWithValue("@km", Convert.ToDecimal(txtMesafeKm.Text));
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            XtraMessageBox.Show("Güzergah eklendi.");
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliGuzergahId == -1)
                return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd =
                    new SqlCommand("DELETE FROM Guzergahlar WHERE GuzergahId=@id", con);
                cmd.Parameters.AddWithValue("@id", _seciliGuzergahId);
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            XtraMessageBox.Show("Güzergah silindi.");
        }

        private void simpleButton2_Click_1(object sender, EventArgs e)
        {
            if (_seciliGuzergahId == -1)
            {
                XtraMessageBox.Show("Lütfen güncellenecek güzergahı seçiniz.");
                return;
            }

            if (lookUpEdit1.EditValue == null || lookUpEdit2.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            if (lookUpEdit1.EditValue.Equals(lookUpEdit2.EditValue))
            {
                XtraMessageBox.Show("Nereden ve Nereye aynı olamaz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string q = @"UPDATE Guzergahlar
                             SET CikisSehirId=@n1,
                                 VarisSehirId=@n2,
                                 MesafeKm=@km
                             WHERE GuzergahId=@id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@n1", lookUpEdit1.EditValue);
                cmd.Parameters.AddWithValue("@n2", lookUpEdit2.EditValue);
                cmd.Parameters.AddWithValue("@km", Convert.ToDecimal(txtMesafeKm.Text));
                cmd.Parameters.AddWithValue("@id", _seciliGuzergahId);
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            XtraMessageBox.Show("Güzergah güncellendi.");
        }

        private void KullancigridView2_FocusedRowChanged_1(
            object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0)
                return;

            _seciliGuzergahId = Convert.ToInt32(
                KullancigridView2.GetFocusedRowCellValue("GuzergahId"));

            lookUpEdit1.EditValue =
                KullancigridView2.GetFocusedRowCellValue("CikisSehirId");

            lookUpEdit2.EditValue =
                KullancigridView2.GetFocusedRowCellValue("VarisSehirId");

            txtMesafeKm.Text =
                KullancigridView2.GetFocusedRowCellValue("MesafeKm")?.ToString();
        }
        void Temizle()
        {
            lookUpEdit1.EditValue = null;
            lookUpEdit2.EditValue = null;
            txtMesafeKm.Text = "";
            lblGuzargahId.Text = "";
            _seciliGuzergahId = -1;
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
            biletAl.Show();
            this.Hide();
        }

        private void barbtnOtobus_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminOtobusYonetimi adminOtobus = new AdminOtobusYonetimi(_firmaId);
            adminOtobus.Show();
            this.Hide();
        }

        private void barbtnSeferler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminSeferlerYonetimi adminSeferler = new AdminSeferlerYonetimi(_firmaId);
            adminSeferler.Show();
            this.Hide();
        }

        private void barbtnGelenMesajlar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }
    }
}
