using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AdminDestekFormu : Form    {
        string baglanti = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        int seciliBiletId = -1;

        public AdminDestekFormu()
        {
            InitializeComponent();
        }

        private void AdminDestekFormu_Load(object sender, EventArgs e)
        {
            MesajlariYukle();
        }

        private void MesajlariYukle()
        {
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MesajId, YolcuAdSoyad, Telefon, TcKimlikNo, Mesaj, GonderimTarihi, Durum FROM DestekMesajlari ORDER BY GonderimTarihi DESC",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMesajlar.DataSource = dt;
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTcAra.Text))
            {
                MessageBox.Show("TC giriniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                string sql = @"
                SELECT b.BiletId, y.AdSoyad, s.SeferId, b.KoltukNo, b.RezervasyonTarihi
                FROM Biletler b
                INNER JOIN Yolcular y ON b.YolcuId = y.YolcuId
                INNER JOIN Seferler s ON b.SeferId = s.SeferId
                WHERE y.TcKimlikNo = @tc";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@tc", txtTcAra.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBilet.DataSource = dt;
            }
        }


        private void dgvBilet_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBilet.SelectedRows.Count > 0)
                seciliBiletId = Convert.ToInt32(dgvBilet.SelectedRows[0].Cells["BiletId"].Value);
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (seciliBiletId == -1)
            {
                MessageBox.Show("İptal edilecek bileti seçin.");
                return;
            }

            if (MessageBox.Show("Bilet iptal edilsin mi?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Biletler WHERE BiletId=@id", con);
                cmd.Parameters.AddWithValue("@id", seciliBiletId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Bilet iptal edildi");
            btnAra.PerformClick();
        }

        private void dgvMesajlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMesajlar.Rows[e.RowIndex];
            txtTcAra.Text = row.Cells["TcKimlikNo"].Value.ToString();
        }

    }
}