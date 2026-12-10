using System;
using System.Globalization;

namespace CeviriUygulamasi.Servisler
{
    public static class KullanimSayaci
    {
        public const int GunlukSinir = 5000;
        private const string TarihAnahtari = "KullanimTarihi";
        private const string SayiAnahtari = "KullanimKarakter";

        public static int Bugun
        {
            get
            {
                if (AyarDeposu.Oku(TarihAnahtari) != BugununTarihi())
                {
                    return 0;
                }
                int sayi;
                return int.TryParse(AyarDeposu.Oku(SayiAnahtari), out sayi) ? sayi : 0;
            }
        }

        public static void Ekle(int karakterSayisi)
        {
            int yeni = Bugun + Math.Max(0, karakterSayisi);
            AyarDeposu.Kaydet(TarihAnahtari, BugununTarihi());
            AyarDeposu.Kaydet(SayiAnahtari, yeni.ToString(CultureInfo.InvariantCulture));
        }

        private static string BugununTarihi()
        {
            return DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
