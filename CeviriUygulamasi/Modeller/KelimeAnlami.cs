using System.Collections.Generic;

namespace CeviriUygulamasi.Modeller
{
    public class KelimeAnlami
    {
        public string Tur { get; }
        public List<KelimeTanimi> Tanimlar { get; } = new List<KelimeTanimi>();

        public KelimeAnlami(string tur)
        {
            Tur = tur;
        }

        public string TurkceTur
        {
            get
            {
                switch ((Tur ?? "").ToLowerInvariant())
                {
                    case "noun":
                        return "isim";
                    case "verb":
                        return "fiil";
                    case "adjective":
                        return "sıfat";
                    case "adverb":
                        return "zarf";
                    case "pronoun":
                        return "zamir";
                    case "preposition":
                        return "edat";
                    case "conjunction":
                        return "bağlaç";
                    case "interjection":
                        return "ünlem";
                    default:
                        return Tur;
                }
            }
        }
    }
}
