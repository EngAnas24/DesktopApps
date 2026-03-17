using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminGuzergahYonetimiFormu : Form
    {
        int _firmaId;
        int _seciliGuzergahId = -1;

        string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminGuzergahYonetimiFormu(int firmaId)
        {
            InitializeComponent();
            _firmaId = firmaId;

        }

        private void AdminGuzergahYonetimiFormu_Load(object sender, EventArgs e)
        {
            if (_firmaId <= 0)
            {
                MessageBox.Show("Firma bilgisi alınamadı.");
                this.Close();
                return;
            }

            SehirleriYukle();
            GuzergahlariYukle();
        }

        void SehirleriYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT SehirId, SehirAdi FROM Sehirler", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbNereden.DataSource = dt.Copy();
                cmbNereden.DisplayMember = "SehirAdi";
                cmbNereden.ValueMember = "SehirId";

                cmbNereye.DataSource = dt;
                cmbNereye.DisplayMember = "SehirAdi";
                cmbNereye.ValueMember = "SehirId";
            }

            cmbNereden.SelectedIndex = -1;
            cmbNereye.SelectedIndex = -1;
        }

        public void GuzergahlariYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"SELECT g.GuzergahId,
                                    g.CikisSehirId,
                                    g.VarisSehirId,
                                    s1.SehirAdi AS Nereden,
                                    s2.SehirAdi AS Nereye,
                                    g.MesafeKm
                             FROM Guzergahlar g
                             JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                             JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                             WHERE g.FirmaId=@sid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@sid", _firmaId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGuzergahlar.DataSource = dt;


                if (dgvGuzergahlar.Columns["CikisSehirId"] != null)
                    dgvGuzergahlar.Columns["CikisSehirId"].Visible = false;
                if (dgvGuzergahlar.Columns["VarisSehirId"] != null)
                    dgvGuzergahlar.Columns["VarisSehirId"].Visible = false;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbNereden.SelectedIndex == -1 || cmbNereye.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            if (cmbNereden.SelectedValue.Equals(cmbNereye.SelectedValue))
            {
                MessageBox.Show("Nereden ve Nereye aynı olamaz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"INSERT INTO Guzergahlar 
                             (FirmaId, CikisSehirId, VarisSehirId, MesafeKm)
                             VALUES (@sid,@n1,@n2,@km)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@sid", _firmaId);
                cmd.Parameters.AddWithValue("@n1", cmbNereden.SelectedValue);
                cmd.Parameters.AddWithValue("@n2", cmbNereye.SelectedValue);
                cmd.Parameters.AddWithValue("@km", nudMesafeKm.Value);
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            MessageBox.Show("Güzergah eklendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvGuzergahlar.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(
                dgvGuzergahlar.SelectedRows[0].Cells["GuzergahId"].Value);

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Guzergahlar WHERE GuzergahId=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            MessageBox.Show("Güzergah silindi.");
        }


        private void dgvGuzergahlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvGuzergahlar.Rows[e.RowIndex];
            _seciliGuzergahId = Convert.ToInt32(row.Cells["GuzergahId"].Value);

            cmbNereden.SelectedValue = Convert.ToInt32(row.Cells["CikisSehirId"].Value);
            cmbNereye.SelectedValue = Convert.ToInt32(row.Cells["VarisSehirId"].Value);
            nudMesafeKm.Value = Convert.ToDecimal(row.Cells["MesafeKm"].Value);
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliGuzergahId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek güzergahı seçiniz.");
                return;
            }

            if (cmbNereden.SelectedIndex == -1 || cmbNereye.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            if (cmbNereden.SelectedValue.Equals(cmbNereye.SelectedValue))
            {
                MessageBox.Show("Nereden ve Nereye aynı olamaz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"UPDATE Guzergahlar 
                             SET CikisSehirId = @n1,
                                 VarisSehirId = @n2,
                                 MesafeKm = @km
                             WHERE GuzergahId = @id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@n1", cmbNereden.SelectedValue);
                cmd.Parameters.AddWithValue("@n2", cmbNereye.SelectedValue);
                cmd.Parameters.AddWithValue("@km", nudMesafeKm.Value);
                cmd.Parameters.AddWithValue("@id", _seciliGuzergahId);
                cmd.ExecuteNonQuery();
            }

            GuzergahlariYukle();
            Temizle();
            MessageBox.Show("Güzergah güncellendi.");
        }

        void Temizle()
        {
            cmbNereden.SelectedIndex = -1;
            cmbNereye.SelectedIndex = -1;
            _seciliGuzergahId = -1;
        }

        private void nudMesafeKm_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
