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
    public partial class Giriş : Form
    {
        public Giriş()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (ad == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.");
                return;
            }

            string tip = rdoPersonel.Checked ? "Personel" : "Musteri";

            Kullanici k = Veri.KullaniciDogrula(ad, sifre);

            if (k == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış.");
                return;
            }

            if ((tip == "Personel" && !(k is Personel)) || (tip == "Musteri" && !(k is Musteri)))
            {
                MessageBox.Show("Seçtiğiniz kullanıcı tipi hesapla uyuşmuyor.");
                return;
            }

            MessageBox.Show(k.YetkiGoster());

            Sipariş s = new Sipariş();
            s.Show();
            this.Hide();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
        private void Giriş_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
    }
    

