using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proje.demo
{
   
        static class NumaraUretici
        {
            private static int sayac = 0;

            public static string YeniIrsaliyeNo()
            {
                sayac++;
                return "IRS-" + sayac;
            }
        }

        abstract class Belge
        {
            protected SiparisKaydi siparis;

            public Belge(SiparisKaydi siparis)
            {
                this.siparis = siparis;
            }

            public abstract string Yazdir();
        }

        class Irsaliye : Belge
        {
            private string irsaliyeNo;

            public Irsaliye(SiparisKaydi siparis) : base(siparis)
            {
                irsaliyeNo = NumaraUretici.YeniIrsaliyeNo();
            }

            public override string Yazdir()
            {
                return "IRSALIYE No: " + irsaliyeNo + "\r\n"
                     + "Siparis No: " + siparis.SiparisNo + "\r\n"
                     + "Musteri: " + siparis.Musteri + "\r\n"
                     + "Urun: " + siparis.Urun + " - " + siparis.Miktar + " adet";
            }
        }

        class Etiket : Belge
        {
            public Etiket(SiparisKaydi siparis) : base(siparis) { }

            public override string Yazdir()
            {
                return "ETIKET: " + siparis.Musteri + " / " + siparis.SiparisNo;
            }
        }
    
}
