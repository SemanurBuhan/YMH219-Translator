namespace CeviriUygulamasi.Modeller
{
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public string KisaKod
        {
            get
            {
                string kisa = Kod.Split('-')[0];
                return kisa.ToUpperInvariant();
            }
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}
