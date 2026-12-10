namespace CeviriUygulamasi.Modeller
{
    public class MetinParcasi
    {
        public string Metin { get; }
        public string Ayirici { get; }

        public MetinParcasi(string metin, string ayirici)
        {
            Metin = metin;
            Ayirici = ayirici;
        }
    }
}
