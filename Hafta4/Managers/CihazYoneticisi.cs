using System;
using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Models;
using EvCihazYonetimi.Services;

namespace EvCihazYonetimi.Managers
{
    // Cihaz listesini, otomasyon senaryolarını ve cihaz işlemlerini yöneten sınıf
    public class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;
        private DosyaKayitServisi dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            this.bildirimServisi = bildirimServisi;
            this.dosyaKayitServisi = dosyaKayitServisi;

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

            string mesaj = $"{yeniCihaz.Ad} (Kimlik: {yeniCihaz.Kimlik}) sisteme eklendi.";
            bildirimServisi.BildirimGonder(mesaj);
            dosyaKayitServisi.KayitEkle($"Cihaz Ekleme - {mesaj}");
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
                    string mesaj = $"{bulunanCihaz.Ad} açıldı.";
                    bildirimServisi.BildirimGonder(mesaj);
                    dosyaKayitServisi.KayitEkle($"Cihaz Açma - {mesaj}");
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
                    string mesaj = $"{bulunanCihaz.Ad} kapatıldı.";
                    bildirimServisi.BildirimGonder(mesaj);
                    dosyaKayitServisi.KayitEkle($"Cihaz Kapatma - {mesaj}");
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
                            string mesaj = "";
                            switch (bulunanCihaz)
                            {
                                case Lamba lamba:
                                    mesaj = $"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.";
                                    break;
                                case Klima klima:
                                    mesaj = $"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandı.";
                                    break;
                            }
                            bildirimServisi.BildirimGonder(mesaj);
                            dosyaKayitServisi.KayitEkle($"Cihaz Ayarlama - {mesaj}");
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

        // Hangi senaryonun çalıştırıldığını bilmeden ISenaryo interface'i üzerinden çalıştırır
        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null)
            {
                Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
                return;
            }

            senaryo.Calistir(cihazlar);

            string mesaj = $"{senaryo.SenaryoAdi} çalıştırıldı.";
            bildirimServisi.BildirimGonder(mesaj);
            dosyaKayitServisi.KayitEkle($"Senaryo Çalıştırma - {mesaj}");
        }

        public void IslemGecmisiniGoster()
        {
            dosyaKayitServisi.GecmisiGoster();
        }
    }
}
