using System;
using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Models;

namespace EvCihazYonetimi
{
    class Program
    {
        static void Main(string[] args)
        {
            // Başlangıçta örnek cihazlar (hepsi kapalı başlar)
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Yatak Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== Evdeki Cihazları Yönetme ===");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;
                    case "5":
                        CihazAyarla(cihazlar);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Program sonlandırılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0 ile 5 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            // Aynı kimlikte cihaz var mı kontrolü
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                {
                    Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                    return;
                }
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş bırakılamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçiniz:");
            Console.WriteLine("1. Lamba");
            Console.WriteLine("2. Klima");
            Console.WriteLine("3. Güvenlik Sistemi");
            Console.Write("Tür (1-3): ");

            string turSecim = Console.ReadLine();
            Cihaz yeniCihaz = null;

            switch (turSecim)
            {
                case "1":
                    yeniCihaz = new Lamba(kimlik, ad.Trim());
                    break;
                case "2":
                    yeniCihaz = new Klima(kimlik, ad.Trim());
                    break;
                case "3":
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad.Trim());
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                    return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Yeni cihaz eklendi (Başlangıç durumu: Kapalı).");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilacakMi)
        {
            Console.Write("İşlem yapmak istediğiniz cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            Cihaz bulunanCihaz = CihazBul(cihazlar, kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            switch (acilacakMi)
            {
                case true:
                    bulunanCihaz.Ac();
                    break;
                case false:
                    bulunanCihaz.Kapat();
                    break;
            }
        }

        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Console.Write("Ayarlamak istediğiniz cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            Cihaz bulunanCihaz = CihazBul(cihazlar, kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            // Sadece IAyarlanabilir arayüzünü uygulayan cihazlar (Lamba ve Klima) ayarlanabilir
            switch (bulunanCihaz)
            {
                case IAyarlanabilir ayarlanabilirCihaz:
                    if (!bulunanCihaz.AcikMi)
                    {
                        Console.WriteLine($"Uyarı: {bulunanCihaz.Ad} şu anda kapalı. Ayar yapabilmek için önce cihazı açınız.");
                        return;
                    }

                    switch (bulunanCihaz)
                    {
                        case Lamba _:
                            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
                            break;
                        case Klima _:
                            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
                            break;
                    }

                    if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz. Mevcut değer değiştirilmedi.");
                        return;
                    }

                    ayarlanabilirCihaz.Ayarla(yeniDeger);
                    break;

                default:
                    Console.WriteLine($"Bilgi: {bulunanCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                    break;
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }
    }
}
