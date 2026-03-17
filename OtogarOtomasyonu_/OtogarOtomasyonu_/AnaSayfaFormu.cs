using BLL.IServices;
using BLL.Services;
using BLL.Services;
using OtobusOtomasyonu_;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu_
{
    public partial class AnaSayfaFormu : Form
    {
        private readonly ISeferService _seferService;
        private readonly AdminService admin;
        private readonly FirmaService firma;
        private readonly KullaniciService kullaniciService;
        private readonly string _connectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AnaSayfaFormu(ISeferService seferService,
            KullaniciService kullanciService,
            AdminService admin,FirmaService firma)
        {
            InitializeComponent();
            _seferService = seferService;
            this.admin = admin;
            this.firma = firma;
            kullanciService = kullanciService;
        }

        private void AnaSayfaFormu_Load(object sender, EventArgs e)
        {
            SehirleriYukle();
            dtpTarih.Value = DateTime.Today;
            dtpTarih.MinDate = DateTime.Today;
        }

        // 🔹 Şehirleri ComboBox'lara yükle
        private void SehirleriYukle()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);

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

        // 🔹 Sefer ara (Service üzerinden)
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

            var seferler = _seferService.Ara(neredenId, nereyeId, tarih);

            dgvSeferler.DataSource = seferler;

            if (dgvSeferler.Columns["SeferId"] != null)
                dgvSeferler.Columns["SeferId"].Visible = false;
        }

        private void tsmiBiletAl_Click(object sender, EventArgs e)
        {
          /*  BiletAlFormu biletAl = new BiletAlFormu();
            biletAl.Show();*/
        }

        private void tsmiCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void girişYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullanciGirisFormu kullanciGiris = new KullanciGirisFormu(kullaniciService);
            kullanciGiris.Show();
        }

        private void adminGirişiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminGirisFormu adminGiris = new AdminGirisFormu(admin,firma, _seferService);
            this.Hide();
            adminGiris.Show();
        }

        private void tsmiDestek_Click(object sender, EventArgs e)
        {
           /* DestekFormu destekFormu = new DestekFormu();
            destekFormu.Show();*/
        }
    }
}
