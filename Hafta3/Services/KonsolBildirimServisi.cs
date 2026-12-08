using System;
using EvCihazYonetimi.Interfaces;

namespace EvCihazYonetimi.Services
{
    // Bildirimleri konsol ekranına yazdıran servis
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }
}
