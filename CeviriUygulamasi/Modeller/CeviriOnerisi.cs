namespace CeviriUygulamasi.Modeller
{
    public class CeviriOnerisi
    {
        public string Metin { get; }
        public double Kalite { get; }

        public CeviriOnerisi(string metin, double kalite)
        {
            Metin = metin;
            Kalite = kalite;
        }
    }
}
