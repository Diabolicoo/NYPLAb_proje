using System;
using System.IO;

namespace EvCihazYonetimi.Services
{
    // Yapılan işlemleri metin dosyasına kaydeden ve işlem geçmişini okuyan servis
    public class DosyaKayitServisi
    {
        private string dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void KayitEkle(string islemMesaji)
        {
            try
            {
                string zamanDamgasi = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                string satir = $"[{zamanDamgasi}] {islemMesaji}";

                // append: true ile mevcut dosyanın sonuna ekleme yapılır
                using (StreamWriter yazici = new StreamWriter(dosyaYolu, true))
                {
                    yazici.WriteLine(satir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Uyarı: İşlem dosyaya kaydedilemedi ({ex.Message}).");
            }
        }

        public void GecmisiGoster()
        {
            if (!File.Exists(dosyaYolu))
            {
                Console.WriteLine("Bilgi: Henüz kayıtlı bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            try
            {
                string[] satirlar = File.ReadAllLines(dosyaYolu);
                if (satirlar.Length == 0)
                {
                    Console.WriteLine("Bilgi: İşlem geçmişi dosyası şu anda boş.");
                    return;
                }

                Console.WriteLine("--- İşlem Geçmişi ---");
                foreach (string satir in satirlar)
                {
                    Console.WriteLine(satir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: İşlem geçmişi okunurken bir sorun oluştu ({ex.Message}).");
            }
        }
    }
}
