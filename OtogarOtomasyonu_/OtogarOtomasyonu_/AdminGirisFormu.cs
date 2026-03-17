using BLL.Services;
using BLL.IServices;
using OtobusOtomasyonu_;
namespace OtobusOtomasyonu_
{
        public partial class AdminGirisFormu : Form
        {
            private readonly AdminService _adminService;
        private readonly FirmaService firmaService;
        private readonly ISeferService seferService;

        public AdminGirisFormu(AdminService adminService
            ,FirmaService firmaService,ISeferService seferService)
            {
                InitializeComponent();
                _adminService = adminService;
            this.firmaService = firmaService;
            this.seferService = seferService;
        }

            private void btnGiris_Click(object sender, EventArgs e)
            {
                string kadi = txtKullaniciAdi.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (kadi == "" || sifre == "")
                {
                    MessageBox.Show("Kullanıcı adı ve şifre giriniz!");
                    return;
                }

                var admin = _adminService.GirisYap(kadi, sifre);

                if (admin != null)
                {
                    MessageBox.Show("Giriş başarılı!");

                    this.Hide();
                AdminSeferYonetimiFormu frm =
                    new AdminSeferYonetimiFormu(admin.FirmaId,seferService);
                frm.Show();
            }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                }
            }

            private void lnklblGiriş_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            {
                AdminKayitFormu adminKayit = new AdminKayitFormu(_adminService,firmaService);
                this.Hide();
                adminKayit.Show();
            }
        }
    }

