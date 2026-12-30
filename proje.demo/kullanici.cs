using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proje.demo
{
    
        abstract class Kullanici
        {
          
            private string kullaniciAdi;
            private string sifre;

            public Kullanici(string kullaniciAdi, string sifre)
            {
                this.kullaniciAdi = kullaniciAdi;
                this.sifre = sifre;
            }

           
            public string KullaniciAdi
            {
                get { return kullaniciAdi; }
                set { kullaniciAdi = value; }
            }

            public string Sifre
            {
                get { return sifre; }
                set { sifre = value; }
            }

            
            public abstract string YetkiGoster();    
        }

       
        class Personel : Kullanici
        {
            public Personel(string ad, string sifre) : base(ad, sifre) { }

            public override string YetkiGoster()
            {
                return "Personel girişi: sipariş, sevkiyat ve paketleme yapabilirsiniz.";
            }
        }

        class Musteri : Kullanici
        {
            public Musteri(string ad, string sifre) : base(ad, sifre) { }

            public override string YetkiGoster()
            {
                return "Müşteri girişi: sipariş verebilirsiniz.";
            }
        }
    }

