namespace CeviriUygulamasi.Modeller
{
    public class KelimeTanimi
    {
        public string Metin { get; }
        public string Ornek { get; }

        public KelimeTanimi(string metin, string ornek)
        {
            Metin = metin;
            Ornek = ornek;
        }
    }
}
