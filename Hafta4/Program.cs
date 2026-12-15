using System;
using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Managers;
using EvCihazYonetimi.Models;
using EvCihazYonetimi.Scenarios;
using EvCihazYonetimi.Services;

namespace EvCihazYonetimi
{
    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

            // Mevcut otomasyon senaryoları listesi (ISenaryo arayüzü üzerinden tutulur)
            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== Evdeki Cihazları Yönetme (Final Sürüm) ===");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("6. Senaryo Çalıştır");
                Console.WriteLine("7. İşlem Geçmişini Göster");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkleEkrani(yonetici);
                        break;
                    case "3":
                        CihazDurumEkrani(yonetici, true);
                        break;
                    case "4":
                        CihazDurumEkrani(yonetici, false);
                        break;
                    case "5":
                        CihazAyarlaEkrani(yonetici);
                        break;
                    case "6":
                        SenaryoCalistirEkrani(yonetici, senaryolar);
                        break;
                    case "7":
                        yonetici.IslemGecmisiniGoster();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Program sonlandırılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0 ile 7 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        static void YeniCihazEkleEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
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

            yonetici.CihazEkle(yeniCihaz);
        }

        static void CihazDurumEkrani(CihazYoneticisi yonetici, bool acilacakMi)
        {
            Console.Write("İşlem yapmak istediğiniz cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            switch (acilacakMi)
            {
                case true:
                    yonetici.CihazAc(kimlik);
                    break;
                case false:
                    yonetici.CihazKapat(kimlik);
                    break;
            }
        }

        static void CihazAyarlaEkrani(CihazYoneticisi yonetici)
        {
            Console.Write("Ayarlamak istediğiniz cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            Cihaz bulunanCihaz = yonetici.CihazBul(kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            switch (bulunanCihaz)
            {
                case IAyarlanabilir _:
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

                    yonetici.CihazAyarla(kimlik, yeniDeger);
                    break;

                default:
                    Console.WriteLine($"Bilgi: {bulunanCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                    break;
            }
        }

        static void SenaryoCalistirEkrani(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
        {
            Console.WriteLine("--- Mevcut Otomasyon Senaryoları ---");
            for (int i = 0; i < senaryolar.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {senaryolar[i].SenaryoAdi}");
            }
            Console.Write("Çalıştırmak istediğiniz senaryoyu seçiniz: ");

            if (!int.TryParse(Console.ReadLine(), out int senaryoSecim))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz.");
                return;
            }

            if (senaryoSecim < 1 || senaryoSecim > senaryolar.Count)
            {
                Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
                return;
            }

            ISenaryo secilenSenaryo = senaryolar[senaryoSecim - 1];
            yonetici.SenaryoCalistir(secilenSenaryo);
        }
    }
}
