using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminSeferYonetimiFormu : Form
    {
        int _firmaId;
        int _seciliSeferId = -1;

        string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminSeferYonetimiFormu(int firmaId)
        {
            InitializeComponent();
            _firmaId = firmaId;
        }

        private void AdminSeferYonetimiFormu_Load(object sender, EventArgs e)
        {
            if (_firmaId <= 0)
            {
                MessageBox.Show("Firma bilgisi alınamadı.");
                this.Close();
                return;
            }

            GuzergahlariYukle();
            OtobusleriYukle();
            SeferleriYukle();
        }

        void GuzergahlariYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"SELECT g.GuzergahId,
                                    s1.SehirAdi + ' - ' + s2.SehirAdi AS Gosterim
                             FROM Guzergahlar g
                             JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                             JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                             WHERE g.FirmaId=@fid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@fid", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbGuzergah.DataSource = dt;
                cmbGuzergah.DisplayMember = "Gosterim";
                cmbGuzergah.ValueMember = "GuzergahId";
            }
            cmbGuzergah.SelectedIndex = -1;
        }

        void OtobusleriYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = "SELECT OtobusId, Plaka FROM Otobusler WHERE FirmaId=@fid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@fid", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbOtobus.DataSource = dt;
                cmbOtobus.DisplayMember = "Plaka";
                cmbOtobus.ValueMember = "OtobusId";
            }
            cmbOtobus.SelectedIndex = -1;
        }

        void SeferleriYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"SELECT sf.SeferId,
                                    sf.GuzergahId,
                                    sf.OtobusId,
                                    s1.SehirAdi + ' - ' + s2.SehirAdi AS Guzergah,
                                    o.Plaka,
                                    sf.KalkisZamani,
                                    sf.Ucret
                             FROM Seferler sf
                             JOIN Guzergahlar g ON sf.GuzergahId = g.GuzergahId
                             JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                             JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                             JOIN Otobusler o ON sf.OtobusId = o.OtobusId
                             WHERE g.FirmaId=@fid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@fid", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSeferler.DataSource = dt;

                if (dgvSeferler.Columns["GuzergahId"] != null)
                    dgvSeferler.Columns["GuzergahId"].Visible = false;
                if (dgvSeferler.Columns["OtobusId"] != null)
                    dgvSeferler.Columns["OtobusId"].Visible = false;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbGuzergah.SelectedIndex == -1 || cmbOtobus.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen güzergah ve otobüs seçiniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"INSERT INTO Seferler 
                             (GuzergahId, OtobusId, KalkisZamani, Ucret)
                             VALUES (@g,@o,@k,@u)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.Add("@g", SqlDbType.Int).Value = cmbGuzergah.SelectedValue;
                cmd.Parameters.Add("@o", SqlDbType.Int).Value = cmbOtobus.SelectedValue;
                cmd.Parameters.Add("@k", SqlDbType.DateTime).Value = dtpKalkis.Value;

                var p = cmd.Parameters.Add("@u", SqlDbType.Decimal);
                p.Precision = 10;
                p.Scale = 2;
                p.Value = nudUcret.Value;

                cmd.ExecuteNonQuery();
            }

            SeferleriYukle();
            MessageBox.Show("Sefer eklendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSeferler.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(
                dgvSeferler.SelectedRows[0].Cells["SeferId"].Value);

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                SqlCommand cmd =
                    new SqlCommand("DELETE FROM Seferler WHERE SeferId=@id", con);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }

            SeferleriYukle();
            MessageBox.Show("Sefer silindi.");
        }

        private void dgvSeferler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSeferler.Rows[e.RowIndex];
            _seciliSeferId = Convert.ToInt32(row.Cells["SeferId"].Value);

            cmbGuzergah.SelectedValue = Convert.ToInt32(row.Cells["GuzergahId"].Value);
            cmbOtobus.SelectedValue = Convert.ToInt32(row.Cells["OtobusId"].Value);

            dtpKalkis.Value = Convert.ToDateTime(row.Cells["KalkisZamani"].Value);
            nudUcret.Value = Convert.ToDecimal(row.Cells["Ucret"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSeferId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek seferi seçiniz.");
                return;
            }

            if (cmbGuzergah.SelectedValue == null || cmbOtobus.SelectedValue == null)
            {
                MessageBox.Show("Lütfen güzergah ve otobüs seçiniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"UPDATE Seferler 
                             SET GuzergahId=@g,
                                 OtobusId=@o,
                                 KalkisZamani=@k,
                                 Ucret=@u
                             WHERE SeferId=@id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.Add("@g", SqlDbType.Int).Value = cmbGuzergah.SelectedValue;
                cmd.Parameters.Add("@o", SqlDbType.Int).Value = cmbOtobus.SelectedValue;
                cmd.Parameters.Add("@k", SqlDbType.DateTime).Value = dtpKalkis.Value;

                var p = cmd.Parameters.Add("@u", SqlDbType.Decimal);
                p.Precision = 10;
                p.Scale = 2;
                p.Value = nudUcret.Value;

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = _seciliSeferId;

                cmd.ExecuteNonQuery();
            }

            _seciliSeferId = -1;
            SeferleriYukle();
            MessageBox.Show("Sefer güncellendi.");
        }

        private void güzergahYonetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AdminGuzergahYonetimiFormu(_firmaId).Show();
        }

        private void otobusYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AdminOtobusYonetimiFormu().Show();
        }

        private void gelenMasajlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AdminDestekFormu().Show();
        }

    }
}
