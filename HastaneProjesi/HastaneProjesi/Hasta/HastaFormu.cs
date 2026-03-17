using BLL.Hasta;
using System.Data;

namespace HastaneProjesi
{
    public partial class HastaForm : Form
    {
        public HastaForm()
        {
            InitializeComponent();

            cmbCinsiyet.Items.Add("Erkek");
            cmbCinsiyet.Items.Add("Kadın");
            cmbCinsiyet.SelectedIndex = 0;

            YukleMahalle();
            YukleHastalar();
        }

        private void YukleHastalar()
        {
            Hasta hasta = new Hasta();
            dgvHastalar.DataSource = hasta.GetAll();
            dgvHastalar.Columns["Id"].Visible = false;
            dgvHastalar.Columns["MahalleId"].Visible = false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Hasta hasta = new Hasta();

                hasta.Ekle(
                    txtAd.Text,
                    txtSoyad.Text,
                    int.Parse(txtYas.Text),
                    cmbCinsiyet.SelectedItem.ToString(),
                    Convert.ToInt32(cmbMahalle.SelectedValue)
                );

                MessageBox.Show("Hasta başarıyla eklendi");
                YukleHastalar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Guncelme_Click(object sender, EventArgs e)
        {
            try
            {
                Hasta hasta = new Hasta();

                hasta.Guncelle(
                    int.Parse(lblId.Text),
                    txtAd.Text,
                    txtSoyad.Text,
                    int.Parse(txtYas.Text),
                    cmbCinsiyet.SelectedItem.ToString(),
                    Convert.ToInt32(cmbMahalle.SelectedValue)
                );

                MessageBox.Show("Hasta güncellendi");
                YukleHastalar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvHastalar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHastalar.Rows[e.RowIndex];

            lblId.Text = row.Cells["Id"].Value.ToString();
            txtAd.Text = row.Cells["Ad"].Value.ToString();
            txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
            txtYas.Text = row.Cells["Yas"].Value.ToString();
            cmbCinsiyet.SelectedItem = row.Cells["Cinsiyet"].Value.ToString();
            cmbMahalle.SelectedValue = row.Cells["MahalleId"].Value;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                Hasta hasta = new Hasta();
                hasta.Sil(int.Parse(lblId.Text));

                MessageBox.Show("Hasta silindi");
                YukleHastalar();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Temizle()
        {
            lblId.Text = "";
            txtAd.Clear();
            txtSoyad.Clear();
            txtYas.Clear();
            cmbCinsiyet.SelectedIndex = 0;
            cmbMahalle.SelectedIndex = 0;
        }

        public void YukleMahalle()
        {
            Mahalle mahalle = new Mahalle();
            DataTable dt = mahalle.GetAllMahalleler();

            cmbMahalle.DataSource = dt;
            cmbMahalle.ValueMember = "ID";
            cmbMahalle.DisplayMember = "Adi";
            cmbMahalle.SelectedIndex = -1;
        }


    }
}
