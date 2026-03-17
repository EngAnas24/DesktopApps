using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class AnaSayfaFormu : Form
    {

        string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AnaSayfaFormu()
        {
            InitializeComponent();
        }

        private void AnaSayfaFormu_Load(object sender, EventArgs e)
        {
            SehirleriYukle();
            dtpTarih.Value = DateTime.Today;
            dtpTarih.MinDate = DateTime.Today;
        }

        private void SehirleriYukle()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);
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

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (cmbNereden.SelectedIndex == -1 || cmbNereye.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            int neredenId = Convert.ToInt32(cmbNereden.SelectedValue);
            int nereyeId = Convert.ToInt32(cmbNereye.SelectedValue);
            DateTime tarih = dtpTarih.Value.Date;

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                string q = @"
        SELECT s.SeferId,
               sh1.SehirAdi AS Nereden,
               sh2.SehirAdi AS Nereye,
               s.KalkisZamani,
               s.Ucret
        FROM Seferler s
        INNER JOIN Guzergahlar g ON s.GuzergahId = g.GuzergahId
        INNER JOIN Sehirler sh1 ON g.CikisSehirId = sh1.SehirId
        INNER JOIN Sehirler sh2 ON g.VarisSehirId = sh2.SehirId
        WHERE g.CikisSehirId = @n1
          AND g.VarisSehirId = @n2
          AND CAST(s.KalkisZamani AS DATE) = @t";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@n1", neredenId);
                cmd.Parameters.AddWithValue("@n2", nereyeId);
                cmd.Parameters.AddWithValue("@t", tarih);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSeferler.DataSource = dt;
                dgvSeferler.Columns["SeferId"].Visible = false;

            }
        }

        private void tsmiBiletAl_Click(object sender, EventArgs e)
        {
            BiletAlFormu biletAl = new BiletAlFormu();
            biletAl.Show();
        }

        private void tsmiCikis_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void girişYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullanciGirisFormu kullanciGiris = new KullanciGirisFormu();
            kullanciGiris.Show();
        }

        private void adminGirişiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminGirisFormu adminGiris = new AdminGirisFormu();
            this.Hide();
            adminGiris.Show();
        }

        private void tsmiDestek_Click(object sender, EventArgs e)
        {
            DestekFormu destekFormu = new DestekFormu();
            destekFormu.Show();
        }
    }
}
