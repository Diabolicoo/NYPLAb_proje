using System;
using EvCihazYonetimi.Interfaces;

namespace EvCihazYonetimi.Models
{
    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public void Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata: {Ad} kapalı olduğu için parlaklık ayarlanamaz.");
                return;
            }

            if (yeniDeger < 1 || yeniDeger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{Parlaklik}) korundu.");
                return;
            }

            Parlaklik = yeniDeger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }
}
