using System;
using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Models;

namespace EvCihazYonetimi.Managers
{
    // Cihaz listesini ve cihazlar üzerindeki tüm işlemleri yöneten sınıf
    public class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;

        // Bildirim servisi dışarıdan constructor ile verilir (Dependency Injection)
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            this.bildirimServisi = bildirimServisi;

            // Başlangıçta örnek cihazlar (hepsi kapalı başlar)
            cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Yatak Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };
        }

        public Cihaz CihazBul(int kimlik)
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

        public void CihazlariListele()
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

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz bilgisi.");
                return;
            }

            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            cihazlar.Add(yeniCihaz);
            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz bulunanCihaz = CihazBul(kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            bool acildiMi = bulunanCihaz.Ac();
            switch (acildiMi)
            {
                case true:
                    bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} açıldı.");
                    break;
                case false:
                    Console.WriteLine($"Bilgi: {bulunanCihaz.Ad} zaten açık.");
                    break;
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz bulunanCihaz = CihazBul(kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            bool kapandiMi = bulunanCihaz.Kapat();
            switch (kapandiMi)
            {
                case true:
                    bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} kapatıldı.");
                    break;
                case false:
                    Console.WriteLine($"Bilgi: {bulunanCihaz.Ad} zaten kapalı.");
                    break;
            }
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz bulunanCihaz = CihazBul(kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            switch (bulunanCihaz)
            {
                case IAyarlanabilir ayarlanabilirCihaz:
                    if (!bulunanCihaz.AcikMi)
                    {
                        Console.WriteLine($"Uyarı: {bulunanCihaz.Ad} kapalı olduğu için ayarlanamaz.");
                        return;
                    }

                    bool ayarlandiMi = ayarlanabilirCihaz.Ayarla(yeniDeger);
                    switch (ayarlandiMi)
                    {
                        case true:
                            switch (bulunanCihaz)
                            {
                                case Lamba lamba:
                                    bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
                                    break;
                                case Klima klima:
                                    bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandı.");
                                    break;
                            }
                            break;

                        case false:
                            switch (bulunanCihaz)
                            {
                                case Lamba lamba:
                                    Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{lamba.Parlaklik}) korundu.");
                                    break;
                                case Klima klima:
                                    Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({klima.HedefSicaklik} °C) korundu.");
                                    break;
                            }
                            break;
                    }
                    break;

                default:
                    Console.WriteLine($"Bilgi: {bulunanCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                    break;
            }
        }
    }
}
