using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Models;

namespace EvCihazYonetimi.Scenarios
{
    // Gece modunda lambaları kapatıp klimayı 21 °C'ye ayarlayan ve güvenlik sistemini açan senaryo
    public class GeceSenaryosu : ISenaryo
    {
        public string SenaryoAdi => "Gece Senaryosu";

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                switch (cihaz)
                {
                    case Lamba _:
                        cihaz.Kapat();
                        break;
                    case Klima klima:
                        klima.Ac();
                        klima.Ayarla(21);
                        break;
                    case GuvenlikSistemi _:
                        cihaz.Ac();
                        break;
                }
            }
        }
    }
}
