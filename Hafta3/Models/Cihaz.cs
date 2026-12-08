using System;

namespace EvCihazYonetimi.Models
{
    // Bütün cihazların ortak özelliklerini ve temel davranışlarını tutan soyut sınıf
    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false; // Yeni oluşturulan cihazlar kapalı başlar
        }

        public bool Ac()
        {
            if (AcikMi)
            {
                return false;
            }

            AcikMi = true;
            return true;
        }

        public bool Kapat()
        {
            if (!AcikMi)
            {
                return false;
            }

            AcikMi = false;
            return true;
        }

        public abstract void BilgileriGoster();
    }
}
