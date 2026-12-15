using System.Collections.Generic;
using EvCihazYonetimi.Models;

namespace EvCihazYonetimi.Interfaces
{
    // Farklı otomasyon senaryolarını temsil eden arayüz
    public interface ISenaryo
    {
        string SenaryoAdi { get; }
        void Calistir(List<Cihaz> cihazlar);
    }
}
