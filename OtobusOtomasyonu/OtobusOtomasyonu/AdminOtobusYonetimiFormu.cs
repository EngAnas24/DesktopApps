using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminOtobusYonetimiFormu : Form
    {
        int _seciliOtobusId = -1;
        public static class Session
        {
            public static int SirketId;

        }

        string ConnectionString =
            "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminOtobusYonetimiFormu()
        {
            InitializeComponent();
            OtobusleriYukle();

        }

        private void AdminOtobusYonetimiFormu_Load(object sender, EventArgs e)
        {
            FirmalariYukle();
        }

        void FirmalariYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = "SELECT FirmaId, FirmaAdi FROM Firmalar";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbFirmalar.DisplayMember = "FirmaAdi";
                cmbFirmalar.ValueMember = "FirmaId";
                cmbFirmalar.DataSource = dt;
            }
        }

        void OtobusleriYukle()
        {
            if (Session.SirketId <= 0) return;

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"SELECT OtobusId, Plaka, KoltukSayisi 
                             FROM Otobusler 
                             WHERE FirmaId = @sid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@sid", Session.SirketId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOtobusler.DataSource = dt;
            }
        }

        private void cmbFirmalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFirmalar.SelectedValue == null) return;

            Session.SirketId = Convert.ToInt32(cmbFirmalar.SelectedValue);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (Session.SirketId <= 0)
            {
                MessageBox.Show("Lütfen önce bir firma seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen plaka bilgisini giriniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"INSERT INTO Otobusler (FirmaId, Plaka, KoltukSayisi)
                             VALUES (@sid, @plaka, @koltuk)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@sid", Session.SirketId);
                cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim());
                cmd.Parameters.AddWithValue("@koltuk", (int)nudKoltukSayisi.Value);
                cmd.ExecuteNonQuery();
            }

            OtobusleriYukle();
            txtPlaka.Clear();
            MessageBox.Show("Otobüs başarıyla eklendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvOtobusler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek otobüsü seçiniz.");
                return;
            }

            int id = Convert.ToInt32(
                dgvOtobusler.SelectedRows[0].Cells["OtobusId"].Value);

            if (MessageBox.Show("Seçilen otobüs silinsin mi?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                SqlCommand cmd =
                    new SqlCommand("DELETE FROM Otobusler WHERE OtobusId = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            OtobusleriYukle();
            MessageBox.Show("Otobüs silindi.");
        }


        private void btnGuzergahYonetimi_Click(object sender, EventArgs e)
        {
            if (Session.SirketId <= 0)
            {
                MessageBox.Show("Lütfen önce bir firma seçiniz.");
                return;
            }

            AdminGuzergahYonetimiFormu frm =
                new AdminGuzergahYonetimiFormu(Session.SirketId);
            frm.ShowDialog();
        }

        private void dgvOtobusler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvOtobusler.Rows[e.RowIndex];
            _seciliOtobusId = Convert.ToInt32(row.Cells["OtobusId"].Value);

            txtPlaka.Text = row.Cells["Plaka"].Value.ToString();
            nudKoltukSayisi.Value = Convert.ToDecimal(row.Cells["KoltukSayisi"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOtobusId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek otobüsü seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen plaka bilgisini giriniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                string q = @"UPDATE Otobusler 
                             SET Plaka = @plaka,
                                 KoltukSayisi = @koltuk
                             WHERE OtobusId = @id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim());
                cmd.Parameters.AddWithValue("@koltuk", (int)nudKoltukSayisi.Value);
                cmd.Parameters.AddWithValue("@id", _seciliOtobusId);
                cmd.ExecuteNonQuery();
            }

            OtobusleriYukle();
            MessageBox.Show("Otobüs güncellendi.");
        }

    }
}
