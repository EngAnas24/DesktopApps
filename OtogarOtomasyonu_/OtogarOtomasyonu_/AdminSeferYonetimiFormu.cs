using BLL.Services;
using Entities;
using OtobusOtomasyonu_;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BLL.IServices;
namespace OtobusOtomasyonu_
{
    public partial class AdminSeferYonetimiFormu : Form
    {
        private readonly ISeferService _seferService;
        private int _firmaId;

        string ConnectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public AdminSeferYonetimiFormu(int firmaId, ISeferService seferService)
        {
            InitializeComponent();
            _firmaId = firmaId;
            _seferService = seferService;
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

        // 🔹 Güzergahlar ComboBox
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

        // 🔹 Otobüsler ComboBox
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

        // 🔹 Seferleri Grid'e yükle (Service ile)
        void SeferleriYukle()
        {
            var list = _seferService.GetByFirma(_firmaId);
            dgvSeferler.DataSource = list;
        }

        // ➕ Ekle
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbGuzergah.SelectedIndex == -1 || cmbOtobus.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen güzergah ve otobüs seçiniz.");
                return;
            }

            var sefer = new Sefer
            {
                GuzergahId = Convert.ToInt32(cmbGuzergah.SelectedValue),
                OtobusId = Convert.ToInt32(cmbOtobus.SelectedValue),
                KalkisZamani = dtpKalkis.Value,
                Ucret = nudUcret.Value
            };

            _seferService.Add(sefer);
            SeferleriYukle();
            MessageBox.Show("Sefer eklendi.");
        }

        // ❌ Sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSeferler.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(
                dgvSeferler.SelectedRows[0].Cells["SeferId"].Value);

            _seferService.Delete(id);
            SeferleriYukle();
            MessageBox.Show("Sefer silindi.");
        }

        // Menü işlemleri
        private void güzergahYonetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminGuzergahYonetimiFormu frm = new AdminGuzergahYonetimiFormu(_firmaId);
            frm.ShowDialog();
        }

        private void otobusYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
/*            AdminOtobusYonetimiFormu frm = new AdminOtobusYonetimiFormu();
            frm.ShowDialog();*/
        }

       /* private void gelenMasajlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminDestekFormu frm = new AdminDestekFormu();
            frm.ShowDialog();
        }*/
    }
}
