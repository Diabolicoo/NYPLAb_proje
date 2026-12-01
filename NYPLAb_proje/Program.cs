using System;
using System.Collections.Generic;
using System.Linq;

namespace EvCihazYonetimi
{
    // 1. Cihaz türlerini temsil eden enum
    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    // 2. Cihaz sınıfı
    class Cihaz
    {
        // 3. Cihaz bilgileri
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

        // 4. Constructor (Yeni oluşturulan cihaz başlangıçta kapalıdır)
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        // 5. Açma ve kapatma metotları
        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine($"{Ad} açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine($"{Ad} kapatıldı.");
            }
        }

        // 6. Cihaz bilgilerini ekrana yazdıran metot
        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 7. Başlangıçta birkaç akıllı cihaz barındıran List<Cihaz>
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Yatak Odası Kliması", CihazTuru.Klima),
                new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            bool devam = true;

            // 8. Kullanıcı menüsü
            while (devam)
            {
                Console.WriteLine("\n=== Evdeki Cihazları Yönetme ===");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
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
                    case "0":
                        devam = false;
                        Console.WriteLine("Program sonlandırılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0 ile 4 arasında bir değer giriniz.");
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

            // 9. Aynı kimliğe sahip ikinci bir cihazın eklenmesini engelleme
            if (cihazlar.Any(c => c.Kimlik == kimlik))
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
            Console.WriteLine("3. GuvenlikSistemi");
            Console.Write("Tür (1-3): ");

            if (!int.TryParse(Console.ReadLine(), out int turSecim) || !Enum.IsDefined(typeof(CihazTuru), turSecim))
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                return;
            }

            CihazTuru tur = (CihazTuru)turSecim;
            cihazlar.Add(new Cihaz(kimlik, ad.Trim(), tur));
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

            // 10. Olmayan bir cihaz üzerinde işlem yapıldığında hata mesajı gösterme
            Cihaz bulunanCihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (acilacakMi)
                bulunanCihaz.Ac();
            else
                bulunanCihaz.Kapat();
        }
    }
}
