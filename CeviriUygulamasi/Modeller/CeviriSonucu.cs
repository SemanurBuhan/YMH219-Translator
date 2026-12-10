using System.Collections.Generic;

namespace CeviriUygulamasi.Modeller
{
    public class CeviriSonucu
    {
        public string Metin { get; }
        public double Kalite { get; }
        public IReadOnlyList<CeviriOnerisi> Oneriler { get; }
        public int ParcaSayisi { get; }

        public CeviriSonucu(string metin, double kalite, IReadOnlyList<CeviriOnerisi> oneriler, int parcaSayisi = 1)
        {
            Metin = metin;
            Kalite = kalite;
            Oneriler = oneriler ?? new List<CeviriOnerisi>();
            ParcaSayisi = parcaSayisi;
        }
    }
}
