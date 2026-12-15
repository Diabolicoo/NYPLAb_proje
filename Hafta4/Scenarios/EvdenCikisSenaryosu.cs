using System.Collections.Generic;
using EvCihazYonetimi.Interfaces;
using EvCihazYonetimi.Models;

namespace EvCihazYonetimi.Scenarios
{
    // Evden çıkışta lambaları ve klimaları kapatıp güvenlik sistemini açan senaryo
    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string SenaryoAdi => "Evden Çıkış Senaryosu";

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                switch (cihaz)
                {
                    case Lamba _:
                        cihaz.Kapat();
                        break;
                    case Klima _:
                        cihaz.Kapat();
                        break;
                    case GuvenlikSistemi _:
                        cihaz.Ac();
                        break;
                }
            }
        }
    }
}
