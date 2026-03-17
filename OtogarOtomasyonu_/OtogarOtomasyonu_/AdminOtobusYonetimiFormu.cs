using BLL.Services;
using Entities;

namespace OtobusOtomasyonu_
{
    public partial class AdminOtobusYonetimiFormu : Form
    {
        private readonly OtobusService _otobusService;
        private readonly int _firmaId;

        public AdminOtobusYonetimiFormu(int firmaId, OtobusService otobusService)
        {
            InitializeComponent();
            _firmaId = firmaId;
            _otobusService = otobusService;
        }

        private void AdminOtobusYonetimiFormu_Load(object sender, EventArgs e)
        {
            OtobusleriYukle();
        }

        private void OtobusleriYukle()
        {
            dgvOtobusler.DataSource = _otobusService.FirmayaGore(_firmaId);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen plaka giriniz.");
                return;
            }

            var o = new Otobus
            {
                FirmaId = _firmaId,
                Plaka = txtPlaka.Text.Trim(),
                KoltukSayisi = (int)nudKoltukSayisi.Value
            };

            _otobusService.Ekle(o);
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

            if (MessageBox.Show("Seçilen otobüs silinsin mi?",
                "Onay", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            _otobusService.Sil(id);
            OtobusleriYukle();

            MessageBox.Show("Otobüs silindi.");
        }

        private void btnGuzergahYonetimi_Click(object sender, EventArgs e)
        {
   /*         AdminGuzergahYonetimiFormu frm =
                new AdminGuzergahYonetimiFormu(_firmaId);
            frm.ShowDialog();*/
        }
    }
}
