using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public enum DisaAktarmaBicimi
    {
        Metin,
        Csv,
        Json
    }

    public static class GecmisDisaAktarici
    {
        private const char Ayirici = ';';

        public static void Kaydet(string yol, IReadOnlyList<GecmisKaydi> kayitlar, DisaAktarmaBicimi bicim)
        {
            if (kayitlar == null || kayitlar.Count == 0)
            {
                throw new InvalidOperationException("Kaydedilecek bir çeviri yok.");
            }

            switch (bicim)
            {
                case DisaAktarmaBicimi.Json:
                    GecmisDosyasi.Yaz(yol, kayitlar);
                    break;
                case DisaAktarmaBicimi.Csv:
                    File.WriteAllText(yol, CsvOlustur(kayitlar), new UTF8Encoding(true));
                    break;
                default:
                    File.WriteAllText(yol, MetinOlustur(kayitlar), new UTF8Encoding(true));
                    break;
            }
        }

        public static string MetinOlustur(IReadOnlyList<GecmisKaydi> kayitlar)
        {
            StringBuilder metin = new StringBuilder();
            metin.AppendLine("SÖZLÜK VE ÇEVİRİ - ÇEVİRİ GEÇMİŞİ");
            metin.AppendLine("Oluşturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " · " + kayitlar.Count + " kayıt");
            metin.AppendLine(new string('=', 60));
            foreach (GecmisKaydi kayit in kayitlar)
            {
                metin.AppendLine();
                metin.AppendLine("[" + kayit.Tarih.ToString("dd.MM.yyyy HH:mm") + "]  " + DilAdi(kayit.KaynakDil) + " → " + DilAdi(kayit.HedefDil) + (kayit.Favori ? "  ★ Favori" : ""));
                metin.AppendLine("Metin : " + kayit.KaynakMetin);
                metin.AppendLine("Çeviri: " + kayit.CeviriMetni);
            }
            return metin.ToString();
        }

        public static string CsvOlustur(IReadOnlyList<GecmisKaydi> kayitlar)
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(Satir("Tarih", "Kaynak dil", "Hedef dil", "Metin", "Çeviri", "Favori"));
            foreach (GecmisKaydi kayit in kayitlar)
            {
                csv.AppendLine(Satir(kayit.Tarih.ToString("dd.MM.yyyy HH:mm"), DilAdi(kayit.KaynakDil), DilAdi(kayit.HedefDil),
                    kayit.KaynakMetin, kayit.CeviriMetni, kayit.Favori ? "Evet" : "Hayır"));
            }
            return csv.ToString();
        }

        private static string DilAdi(string kod)
        {
            Dil dil = DilListesi.Bul(kod);
            return dil != null ? dil.Ad : kod;
        }

        private static string Satir(params string[] degerler)
        {
            return string.Join(Ayirici.ToString(), degerler.Select(Kacis));
        }

        private static string Kacis(string deger)
        {
            deger = deger ?? "";
            if (deger.IndexOfAny(new[] { Ayirici, '"', '\n', '\r' }) >= 0)
            {
                return "\"" + deger.Replace("\"", "\"\"") + "\"";
            }
            return deger;
        }
    }
}
