using BLL.Services;
using DAL.Repository;
using Entities;

namespace OtobusOtomasyonu_
{
    public partial class AdminGuzergahYonetimiFormu : Form
    {
        int _firmaId;
        int _seciliGuzergahId;
        string _cs =
          "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        GuzergahService _guzergahService;
        SehirService _sehirService;

        public AdminGuzergahYonetimiFormu(int firmaId)
        {
            InitializeComponent();
            _firmaId = firmaId;

            _guzergahService = new GuzergahService(new GuzergahRepository(_cs));
            _sehirService = new SehirService(new SehirRepository(_cs));
        }

        private void AdminGuzergahYonetimiFormu_Load(object sender, EventArgs e)
        {
            SehirleriYukle();
            GuzergahlariYukle();
        }

        void SehirleriYukle()
        {
            var list = _sehirService.GetAll();

            cmbNereden.DataSource = list.ToArray().Clone();
            cmbNereden.DisplayMember = "SehirAdi";
            cmbNereden.ValueMember = "SehirId";

            cmbNereye.DataSource = list;
            cmbNereye.DisplayMember = "SehirAdi";
            cmbNereye.ValueMember = "SehirId";

            cmbNereden.SelectedIndex = -1;
            cmbNereye.SelectedIndex = -1;
        }

        void GuzergahlariYukle()
        {
            dgvGuzergahlar.DataSource =
                _guzergahService.GetByFirma(_firmaId);

            if (dgvGuzergahlar.Columns["CikisSehirId"] != null)
                dgvGuzergahlar.Columns["CikisSehirId"].Visible = false;
            if (dgvGuzergahlar.Columns["VarisSehirId"] != null)
                dgvGuzergahlar.Columns["VarisSehirId"].Visible = false;
            if (dgvGuzergahlar.Columns["GuzergahId"] != null)
                dgvGuzergahlar.Columns["GuzergahId"].Visible = false;
            if (dgvGuzergahlar.Columns["FirmaId"] != null)
                dgvGuzergahlar.Columns["FirmaId"].Visible = false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            var g = new Guzergah
            {
                FirmaId = _firmaId,
                CikisSehirId = (int)cmbNereden.SelectedValue,
                VarisSehirId = (int)cmbNereye.SelectedValue,
                MesafeKm = nudMesafeKm.Value
            };

            _guzergahService.Add(g);
            GuzergahlariYukle();
            MessageBox.Show("Güzergah eklendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(
                dgvGuzergahlar.SelectedRows[0].Cells["GuzergahId"].Value);

            _guzergahService.Delete(id);
            GuzergahlariYukle();
            MessageBox.Show("Güzergah silindi.");
        }
        private void dgvGuzergahlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvGuzergahlar.Rows[e.RowIndex];
            _seciliGuzergahId = Convert.ToInt32(row.Cells["GuzergahId"].Value);

            cmbNereden.SelectedValue = Convert.ToInt32(row.Cells["Nereden"].Value);
            cmbNereye.SelectedValue = Convert.ToInt32(row.Cells["Nereye"].Value);
            nudMesafeKm.Value = Convert.ToDecimal(row.Cells["MesafeKm"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

            var g = new Guzergah
            {
                FirmaId = _firmaId,
                CikisSehirId = (int)cmbNereden.SelectedValue,
                VarisSehirId = (int)cmbNereye.SelectedValue,
                MesafeKm = nudMesafeKm.Value
            };

            _guzergahService.Update(g, _seciliGuzergahId);
            GuzergahlariYukle();
            MessageBox.Show("Güzergah Güncellendi.");
        }

      
    }
}
