using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proje.demo
{
    
        class SiparisKaydi
        {
           
            public static int ToplamSiparisSayisi = 0;

            private string siparisNo;
            private string musteri;
            private string urun;
            private int miktar;
            private int oncelik;    
            private string durum;

            public SiparisKaydi(string musteri, string urun, int miktar, int oncelik)
            {
                ToplamSiparisSayisi++;
                siparisNo = "S-" + (1000 + ToplamSiparisSayisi);
                this.musteri = musteri;
                this.urun = urun;
                Miktar = miktar;
                Oncelik = oncelik;
                durum = "Bekliyor";
            }

            public string SiparisNo
            {
                get { return siparisNo; }
            }

            public string Musteri
            {
                get { return musteri; }
                set { musteri = value; }
            }

            public string Urun
            {
                get { return urun; }
                set { urun = value; }
            }

            public int Miktar
            {
                get { return miktar; }
                set
                {
                    if (value > 0)      
                    {
                        miktar = value;
                    }
                }
            }

            public int Oncelik
            {
                get { return oncelik; }
                set
                {
                    if (value >= 1 && value <= 3)
                    {
                        oncelik = value;
                    }
                }
            }

            public string OncelikAdi
            {
                get
                {
                    if (oncelik == 1) { return "Yüksek"; }
                    if (oncelik == 2) { return "Normal"; }
                    return "Düşük";
                }
            }
            public string Durum
            {
                get { return durum; }
                set { durum = value; }
            }
        }

    }

