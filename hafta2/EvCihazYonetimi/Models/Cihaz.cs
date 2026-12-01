using System;

namespace EvCihazYonetimi.Models
{
    // Bütün cihazların ortak özelliklerini tutan soyut temel sınıf
    abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        public Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false; // Yeni oluşturulan cihazlar kapalı başlar
        }

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
                return;
            }

            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
                return;
            }

            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        public abstract void BilgileriGoster();
    }
}
