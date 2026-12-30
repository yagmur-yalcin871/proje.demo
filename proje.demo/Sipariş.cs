using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proje.demo
{
    public partial class Sipariş : Form
    {
        public Sipariş()
        {
            InitializeComponent();
            this.Load += Sipariş_Load;
        } 
        private void Sipariş_Load(object sender, EventArgs e)
        {
            cmbUrun.Items.Add("Klavye");
            cmbUrun.Items.Add("Fare");
            cmbUrun.Items.Add("Monitör");
            cmbUrun.Items.Add("Kulaklık");

            cmbOncelik.Items.Add("Yüksek");
            cmbOncelik.Items.Add("Normal");
            cmbOncelik.Items.Add("Düşük");

            nudMiktar.Minimum = 1;
            nudMiktar.Value = 1;

            Listele();
        }


        private void Listele()
        {
            Veri.SiparisleriGetir();
            dgvSiparisler.DataSource = null;
            dgvSiparisler.DataSource = Veri.Siparisler;
            if (dgvSiparisler.Columns["Oncelik"] != null)
            {
                dgvSiparisler.Columns["Oncelik"].Visible = false;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtMusteri.Text == "" || cmbUrun.Text == "" || cmbOncelik.Text == "")
            {
                MessageBox.Show("Tüm alanları doldurun.");
                return;
            }

            int adet = (int)nudMiktar.Value;
            int oncelik = cmbOncelik.SelectedIndex + 1;

            Veri.SiparisEkle(txtMusteri.Text, cmbUrun.Text, adet, oncelik);

            Listele();
            txtMusteri.Text = "";
            nudMiktar.Value = 1;
        }

        private void btnSevkiyataGec_Click(object sender, EventArgs e)
        {
            if (Veri.Siparisler.Count == 0)
            {
                MessageBox.Show("Önce sipariş ekleyin.");
                return;
            }

            sevkiyat s = new sevkiyat();
            s.Show();
            this.Hide();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek satırı seçin.");
                return;
            }

            int sira = dgvSiparisler.SelectedRows[0].Index;
            SiparisKaydi secili = Veri.Siparisler[sira];
            Veri.Siparisler.Remove(secili);
            Listele();
        }
    }
}
