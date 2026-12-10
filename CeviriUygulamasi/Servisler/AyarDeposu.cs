using System;
using System.Collections.Generic;
using System.IO;

namespace CeviriUygulamasi.Servisler
{
    public static class AyarDeposu
    {
        public static readonly string UygulamaKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CeviriUygulamasi");

        private static readonly string AyarDosyasi = Path.Combine(UygulamaKlasoru, "ayarlar.txt");

        public static string Oku(string anahtar)
        {
            Dictionary<string, string> ayarlar = HepsiniOku();
            string deger;
            return ayarlar.TryGetValue(anahtar, out deger) ? deger : null;
        }

        public static void Kaydet(string anahtar, string deger)
        {
            Dictionary<string, string> ayarlar = HepsiniOku();
            ayarlar[anahtar] = deger;

            try
            {
                Directory.CreateDirectory(UygulamaKlasoru);
                List<string> satirlar = new List<string>();
                foreach (KeyValuePair<string, string> ayar in ayarlar)
                {
                    satirlar.Add(ayar.Key + "=" + ayar.Value);
                }
                File.WriteAllLines(AyarDosyasi, satirlar);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private static Dictionary<string, string> HepsiniOku()
        {
            Dictionary<string, string> ayarlar = new Dictionary<string, string>();
            try
            {
                if (File.Exists(AyarDosyasi))
                {
                    foreach (string satir in File.ReadAllLines(AyarDosyasi))
                    {
                        int esittir = satir.IndexOf('=');
                        if (esittir > 0)
                        {
                            ayarlar[satir.Substring(0, esittir)] = satir.Substring(esittir + 1);
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
            return ayarlar;
        }
    }
}
