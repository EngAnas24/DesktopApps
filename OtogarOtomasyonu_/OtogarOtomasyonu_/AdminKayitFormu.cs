using BLL.Services;
using Entities;
using System;
using System.Windows.Forms;

namespace OtobusOtomasyonu_
{
    public partial class AdminKayitFormu : Form
    {
        private readonly AdminService _adminService;
        private readonly FirmaService _firmaService;

        public AdminKayitFormu(AdminService adminService, FirmaService firmaService)
        {
            InitializeComponent();
            _adminService = adminService;
            _firmaService = firmaService;
        }

        private void AdminKayitFormu_Load(object sender, EventArgs e)
        {
            cmbSirketAdi.DataSource = _firmaService.TumFirmalar();
            cmbSirketAdi.DisplayMember = "FirmaAdi";
            cmbSirketAdi.ValueMember = "FirmaId";
            cmbSirketAdi.SelectedIndex = -1;
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtSifreTekrar.Text.Trim();
            string telefon = txtbTelefon.Text.Trim();

            if (cmbSirketAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir firma seçiniz.");
                return;
            }

            if (adSoyad == "" || kadi == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            if (_adminService.KullaniciAdiVarMi(kadi))
            {
                MessageBox.Show("Bu admin kullanıcı adı zaten mevcut!");
                return;
            }

            var admin = new Admin
            {
                AdSoyad = adSoyad,
                KullaniciAdi = kadi,
                Sifre = sifre,
                Telefon = telefon,
                FirmaId = Convert.ToInt32(cmbSirketAdi.SelectedValue)
            };

            _adminService.Kaydet(admin);

            MessageBox.Show("Admin başarıyla kaydedildi!");
            this.Close();
        }

        private void lnklbGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
    }
}
