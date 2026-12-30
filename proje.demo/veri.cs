using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace proje.demo
{
    static class Veri
    {
        public static string BaglantiCumlesi = @"Data Source=.\SQLEXPRESS;Initial Catalog=LojistikDB;Integrated Security=True";

        public static SqlConnection BaglantiAl()
        {
            SqlConnection baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }
        public static List<Kullanici> Kullanicilar = new List<Kullanici>();
        public static List<SiparisKaydi> Siparisler = new List<SiparisKaydi>();
        public static List<SiparisKaydi> ToplamaListesi = new List<SiparisKaydi>();
        public static SiparisKaydi PaketlenecekSiparis = null;

        private static bool basladi = false;

        public static void Baslat()
        {
            if (basladi)
            {
                return;
            }
            basladi = true;
            Kullanicilar.Add(new Personel("personel01", "1234"));
            Kullanicilar.Add(new Musteri("musteri01", "1234"));
        }

        public static Kullanici KullaniciDogrula(string ad, string sifre)
        {
            using (SqlConnection baglanti = BaglantiAl())
            {
                string sorgu = "SELECT KullaniciAdi, Sifre, Tip FROM Kullanicilar WHERE KullaniciAdi=@ad AND Sifre=@sifre";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", ad);
                    komut.Parameters.AddWithValue("@sifre", sifre);

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            string tip = okuyucu["Tip"].ToString();
                            string kAd = okuyucu["KullaniciAdi"].ToString();
                            string kSifre = okuyucu["Sifre"].ToString();

                            if (tip == "Personel")
                            {
                                return new Personel(kAd, kSifre);
                            }
                            else
                            {
                                return new Musteri(kAd, kSifre);
                            }
                        }
                    }
                }
            }
            return null;
        }
        public static void SiparisEkle(string musteri, string urun, int adet, int oncelik)
        {
            using (SqlConnection baglanti = BaglantiAl())
            {
                string sorgu = "INSERT INTO Siparisler (Musteri, Urun, Adet, Oncelik, Durum) VALUES (@m, @u, @a, @o, 'Bekliyor')";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@m", musteri);
                    komut.Parameters.AddWithValue("@u", urun);
                    komut.Parameters.AddWithValue("@a", adet);
                    komut.Parameters.AddWithValue("@o", oncelik);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static void SiparisleriGetir()
        {
            Siparisler.Clear();
            using (SqlConnection baglanti = BaglantiAl())
            {
                string sorgu = "SELECT Id, Musteri, Urun, Adet, Oncelik, Durum FROM Siparisler";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        SiparisKaydi s = new SiparisKaydi(
                            okuyucu["Musteri"].ToString(),
                            okuyucu["Urun"].ToString(),
                            Convert.ToInt32(okuyucu["Adet"]),
                            Convert.ToInt32(okuyucu["Oncelik"])
                        );
                        s.Durum = okuyucu["Durum"].ToString();
                        Siparisler.Add(s);
                    }
                }
            }
        }

        public static void SiparisSil(string musteri, string urun, int adet)
        {
            using (SqlConnection baglanti = BaglantiAl())
            {
                string sorgu = "DELETE TOP(1) FROM Siparisler WHERE Musteri=@m AND Urun=@u AND Adet=@a";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@m", musteri);
                    komut.Parameters.AddWithValue("@u", urun);
                    komut.Parameters.AddWithValue("@a", adet);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }


}
