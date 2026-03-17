using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OtogarOtomasyonu;
namespace OtobusOtomasyonu
{
    public partial class AdminSeferlerYonetimi : Form
    {
        int _firmaId;
        int _seciliSeferId = -1;

        string cs = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminSeferlerYonetimi(int firmaId)
        {
            InitializeComponent();
            _firmaId = firmaId;
        }
        private void AdminSeferlerYonetimi_Load(object sender, EventArgs e)
        {
            GuzergahYukle();
            OtobusYukle();
            SeferYukle();
            gridViewSeferler.Columns["SeferId"].Visible = false;
            gridViewSeferler.Columns["GuzergahId"].Visible = false;
            gridViewSeferler.Columns["OtobusId"].Visible = false;
        }
        void GuzergahYukle()
        {
            using (var da = new SqlDataAdapter(
                @"SELECT GuzergahId,
                  s1.SehirAdi + ' - ' + s2.SehirAdi AS Gosterim
                  FROM Guzergahlar g
                  JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                  JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                  WHERE FirmaId = @f", cs))
            {
                da.SelectCommand.Parameters.AddWithValue("@f", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbGuzergah.Properties.DataSource = dt;
                cmbGuzergah.Properties.DisplayMember = "Gosterim";
                cmbGuzergah.Properties.ValueMember = "GuzergahId";
            }
        }

        void OtobusYukle()
        {
            using (var da = new SqlDataAdapter(
                "SELECT OtobusId, Plaka FROM Otobusler WHERE FirmaId=@f", cs))
            {
                da.SelectCommand.Parameters.AddWithValue("@f", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbOtobus.Properties.DataSource = dt;
                cmbOtobus.Properties.DisplayMember = "Plaka";
                cmbOtobus.Properties.ValueMember = "OtobusId";
            }
        }

        void SeferYukle()
        {
            string query = @"
        SELECT 
            sf.SeferId, 
            sf.GuzergahId, 
            sf.OtobusId,
            (s1.SehirAdi + ' -> ' + s2.SehirAdi) AS Gosterim, 
            o.Plaka, 
            sf.KalkisZamani, 
            sf.Ucret
        FROM Seferler sf
        JOIN Otobusler o ON sf.OtobusId = o.OtobusId
        JOIN Guzergahlar g ON sf.GuzergahId = g.GuzergahId
        JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
        JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
        WHERE g.FirmaId = @f"; 

            using (var da = new SqlDataAdapter(query, cs))
            {
                da.SelectCommand.Parameters.AddWithValue("@f", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                gridControlSeferler.DataSource = dt;

                // إخفاء الأعمدة البرمجية
                if (gridViewSeferler.Columns["SeferId"] != null) gridViewSeferler.Columns["SeferId"].Visible = false;
                if (gridViewSeferler.Columns["GuzergahId"] != null) gridViewSeferler.Columns["GuzergahId"].Visible = false;
                if (gridViewSeferler.Columns["OtobusId"] != null) gridViewSeferler.Columns["OtobusId"].Visible = false;

                // تحسين العناوين
                if (gridViewSeferler.Columns["Gosterim"] != null) gridViewSeferler.Columns["Gosterim"].Caption = "Güzergah (Yol)";
                if (gridViewSeferler.Columns["Plaka"] != null) gridViewSeferler.Columns["Plaka"].Caption = "Otobüs Plakası";
                if (gridViewSeferler.Columns["KalkisZamani"] != null) gridViewSeferler.Columns["KalkisZamani"].Caption = "Kalkış Zamanı";
                if (gridViewSeferler.Columns["Ucret"] != null) gridViewSeferler.Columns["Ucret"].Caption = "Fiyat";
            }
        }
        private void gridViewSeferler_FocusedRowChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRow row = gridViewSeferler.GetDataRow(e.FocusedRowHandle);
            if (row == null) return;

            _seciliSeferId = Convert.ToInt32(row["SeferId"]);
            cmbGuzergah.EditValue = row["GuzergahId"];
            cmbOtobus.EditValue = row["OtobusId"];
            dtpKalkis.EditValue = row["KalkisZamani"];
            nudUcret.EditValue = row["Ucret"];
        }

        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Seferler(GuzergahId, OtobusId, KalkisZamani, Ucret)
                      VALUES(@g,@o,@k,@u)", con))
                {
                    cmd.Parameters.AddWithValue("@g", cmbGuzergah.EditValue);
                    cmd.Parameters.AddWithValue("@o", cmbOtobus.EditValue);
                    cmd.Parameters.AddWithValue("@k", dtpKalkis.EditValue);
                    cmd.Parameters.AddWithValue("@u", nudUcret.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            SeferYukle();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (_seciliSeferId == -1) return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd =
                    new SqlCommand("DELETE FROM Seferler WHERE SeferId=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", _seciliSeferId);
                    cmd.ExecuteNonQuery();
                }
            }

            _seciliSeferId = -1;
            SeferYukle();
        }

        private void btnGuncelle_Click_1(object sender, EventArgs e)
        {
            if (_seciliSeferId == -1) return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE Seferler SET
                      GuzergahId=@g, OtobusId=@o,
                      KalkisZamani=@k, Ucret=@u
                      WHERE SeferId=@id", con))
                {
                    cmd.Parameters.AddWithValue("@g", cmbGuzergah.EditValue);
                    cmd.Parameters.AddWithValue("@o", cmbOtobus.EditValue);
                    cmd.Parameters.AddWithValue("@k", dtpKalkis.EditValue);
                    cmd.Parameters.AddWithValue("@u", nudUcret.Value);
                    cmd.Parameters.AddWithValue("@id", _seciliSeferId);

                    cmd.ExecuteNonQuery();
                }
            }
            SeferYukle();
        }

        private void barbtnOtobusler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminOtobusYonetimi adminOtobus = new AdminOtobusYonetimi(_firmaId);
            this.Hide();
            adminOtobus.Show();
        }

        private void barbtnGuzahgar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AdminGozargahYonetimi adminGozargah = new AdminGozargahYonetimi(_firmaId);
            this.Hide();
            adminGozargah.Show();
        }

        private void barbtnBilet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            this.Hide();
            biletAl.Show();
        }

        private void cmbOtobus_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void barbtnAnaSayfa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void gridControlSeferler_FocusedViewChanged(object sender, DevExpress.XtraGrid.ViewFocusEventArgs e)
        {

        }
    }
}
