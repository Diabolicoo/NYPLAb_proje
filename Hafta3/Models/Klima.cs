using System;
using EvCihazYonetimi.Interfaces;

namespace EvCihazYonetimi.Models
{
    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24 °C
        }

        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                return false;
            }

            if (yeniDeger < 16 || yeniDeger > 30)
            {
                return false;
            }

            HedefSicaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }
}
