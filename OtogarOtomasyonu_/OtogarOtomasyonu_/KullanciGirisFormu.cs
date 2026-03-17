using BLL.Services;
using DAL.Repository;
using Entities;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu_
{
    public partial class KullanciGirisFormu : Form
    {
        private readonly KullaniciService _service;

        public KullanciGirisFormu(KullaniciService service)
        {
            InitializeComponent();
            _service = service;
        }
        private void btnGir_Click(object sender, EventArgs e)
        {
            string kadi = txtbKullanciAdi.Text.Trim();
            string sifre = txtbSifre.Text.Trim();

            Kullanici kullanici = _service.GirisYap(kadi, sifre);

            if (kullanici != null)
            {
                MessageBox.Show($"Hoşgeldiniz {kullanici.AdSoyad}");
             //   BiletAlFormu biletAl = new BiletAlFormu();
                this.Hide();
            //    biletAl.Show();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
            }
        }

        private void lnklblKaydOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            KayitOlFormu frm = new KayitOlFormu();
            frm.ShowDialog();
        }
    }
}
