using System.Collections.Generic;

namespace CeviriUygulamasi.Modeller
{
    public class SozlukSonucu
    {
        public string Kelime { get; }
        public string Okunus { get; }
        public List<KelimeAnlami> Anlamlar { get; } = new List<KelimeAnlami>();
        public List<string> EsAnlamlilar { get; } = new List<string>();

        public SozlukSonucu(string kelime, string okunus)
        {
            Kelime = kelime;
            Okunus = okunus;
        }

        public bool Bulundu => Anlamlar.Count > 0;
    }
}
