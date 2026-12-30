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
    public partial class sevkiyat : Form
    {
        private void ListeyiGoster()
        {
            dgvToplama.DataSource = null;
            dgvToplama.DataSource = Veri.ToplamaListesi;
            dgvToplama.Columns["Oncelik"].Visible = false;
        }
        public sevkiyat()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (rdoFifo.Checked == false && rdoLifo.Checked == false)
            {
                MessageBox.Show("FIFO veya LIFO seçin.");
                return;
            }

            Veri.ToplamaListesi.Clear();

          
            for (int oncelik = 1; oncelik <= 3; oncelik++)
            {
                Queue<SiparisKaydi> kuyruk = new Queue<SiparisKaydi>();   
                Stack<SiparisKaydi> yigin = new Stack<SiparisKaydi>();  

                foreach (SiparisKaydi s in Veri.Siparisler)
                {
                    if (s.Oncelik == oncelik && s.Durum == "Bekliyor")
                    {
                        kuyruk.Enqueue(s);
                        yigin.Push(s);
                    }
                }

                if (rdoFifo.Checked)
                {
                    while (kuyruk.Count > 0)
                    {
                        Veri.ToplamaListesi.Add(kuyruk.Dequeue());
                    }
                }
                else
                {
                    while (yigin.Count > 0)
                    {
                        Veri.ToplamaListesi.Add(yigin.Pop());
                    }
                }
            }

            if (Veri.ToplamaListesi.Count == 0)
            {
                MessageBox.Show("Toplanacak sipariş yok.");
            }

            ListeyiGoster();
        }

        private void btnToplandi_Click(object sender, EventArgs e)
        {
            if (dgvToplama.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bir satır seçin.");
                return;
            }

            int sira = dgvToplama.SelectedRows[0].Index;
            Veri.ToplamaListesi[sira].Durum = "Toplandı";
            ListeyiGoster();
        }

        private void btnPaketlemeyeGec_Click(object sender, EventArgs e)
        {
            SiparisKaydi secilen = null;

            foreach (SiparisKaydi s in Veri.ToplamaListesi)
            {
                if (s.Durum == "Toplandı")
                {
                    secilen = s;
                    break;
                }
            }

            if (secilen == null)
            {
                MessageBox.Show("Önce bir siparişi toplandı olarak işaretleyin.");
                return;
            }

            Veri.PaketlenecekSiparis = secilen;

            paketleme_ve_irsaliye p = new paketleme_ve_irsaliye();
            p.Show();
            this.Hide();
        }
    }
}
