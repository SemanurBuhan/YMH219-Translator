using System;
using System.Collections.Generic;
using System.Linq;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public static class DilListesi
    {
        private static readonly List<Dil> diller = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("ar", "Arapça"),
            new Dil("ru", "Rusça"),
            new Dil("az", "Azerbaycanca"),
            new Dil("el", "Yunanca"),
            new Dil("fa", "Farsça"),
            new Dil("hi", "Hintçe"),
            new Dil("ja", "Japonca"),
            new Dil("ko", "Korece"),
            new Dil("nl", "Felemenkçe"),
            new Dil("pl", "Lehçe"),
            new Dil("pt", "Portekizce"),
            new Dil("sv", "İsveççe"),
            new Dil("uk", "Ukraynaca"),
            new Dil("zh-CN", "Çince")
        };

        private static readonly string[] populerKodlar = { "tr", "en", "de", "fr", "es", "ar" };

        public static IReadOnlyList<Dil> Tumu => diller;

        public static IReadOnlyList<Dil> Populer => populerKodlar.Select(Bul).ToList();

        public static IReadOnlyList<Dil> Digerleri => diller.Where(d => !populerKodlar.Contains(d.Kod))
            .OrderBy(d => d.Ad, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), false))
            .ToList();

        public static Dil Bul(string kod)
        {
            return diller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
        }
    }
}
