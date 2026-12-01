using System;
using EvCihazYonetimi.Interfaces;

namespace EvCihazYonetimi.Models
{
    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24 °C
        }

        public void Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata: {Ad} kapalı olduğu için sıcaklık ayarlanamaz.");
                return;
            }

            if (yeniDeger < 16 || yeniDeger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({HedefSicaklik} °C) korundu.");
                return;
            }

            HedefSicaklik = yeniDeger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }
}
