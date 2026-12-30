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
    public partial class paketleme_ve_irsaliye : Form
    {
        public paketleme_ve_irsaliye()
        {
            InitializeComponent();
            this.Load += paketleme_ve_irsaliye_Load;
        }
        private void paketleme_ve_irsaliye_Load(object sender, EventArgs e)
        {
            SiparisKaydi s = Veri.PaketlenecekSiparis;

            if (s == null)
            {
                return;
            }

            txtSiparisNo.ReadOnly = true;
            txtMusteri.ReadOnly = true;
            rtbIrsaliye.ReadOnly = true;

            txtSiparisNo.Text = s.SiparisNo;
            txtMusteri.Text = s.Musteri;

                                                          
            for (int i = 1; i <= s.Miktar; i++)
            {
                clbUrunler.Items.Add(s.Urun + " - " + i + ". adet");
            }
        }

        private void btnPaketle_Click(object sender, EventArgs e)
        {
            SiparisKaydi s = Veri.PaketlenecekSiparis;

            if (s == null)
            {
                MessageBox.Show("Paketlenecek sipariş yok.");
                return;
            }

            if (clbUrunler.CheckedItems.Count != clbUrunler.Items.Count)
            {
                MessageBox.Show("Tüm ürünleri işaretleyin.");
                return;
            }

            s.Durum = "Paketlendi";

           
            List<Belge> belgeler = new List<Belge>();
            belgeler.Add(new Irsaliye(s));
            belgeler.Add(new Etiket(s));

            rtbIrsaliye.Text = "";
            foreach (Belge b in belgeler)
            {
                rtbIrsaliye.Text += b.Yazdir() + "\r\n\r\n";
            }

            MessageBox.Show("Paket hazır.");
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
