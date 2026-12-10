using System;

namespace CeviriUygulamasi.Modeller
{
    public class GecmisKaydi
    {
        public string KaynakDil { get; set; }
        public string HedefDil { get; set; }
        public string KaynakMetin { get; set; }
        public string CeviriMetni { get; set; }
        public DateTime Tarih { get; set; }
        public bool Favori { get; set; }
    }
}
