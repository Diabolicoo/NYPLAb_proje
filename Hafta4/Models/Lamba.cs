using System;
using EvCihazYonetimi.Interfaces;

namespace EvCihazYonetimi.Models
{
    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                return false;
            }

            if (yeniDeger < 1 || yeniDeger > 100)
            {
                return false;
            }

            Parlaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }
}
