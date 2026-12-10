using System;

namespace CeviriUygulamasi.Modeller
{
    public enum CeviriHataTuru
    {
        BaglantiYok,
        ZamanAsimi,
        SinirAsildi,
        GecersizYanit,
        Servis
    }

    public class CeviriHatasi : Exception
    {
        public CeviriHataTuru Tur { get; }

        public CeviriHatasi(CeviriHataTuru tur, string mesaj, Exception icHata = null) : base(mesaj, icHata)
        {
            Tur = tur;
        }

        public string Baslik
        {
            get
            {
                switch (Tur)
                {
                    case CeviriHataTuru.BaglantiYok:
                        return "Bağlantı Yok";
                    case CeviriHataTuru.ZamanAsimi:
                        return "Zaman Aşımı";
                    case CeviriHataTuru.SinirAsildi:
                        return "Günlük Sınır Doldu";
                    default:
                        return "Çeviri Yapılamadı";
                }
            }
        }
    }
}
