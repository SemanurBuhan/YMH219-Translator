using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public static class MyMemoryCozucu
    {
        private const int EnFazlaOneri = 6;
        private const double GuvenilirEslesme = 0.8;

        public static CeviriSonucu Coz(string json, string sorgu = null)
        {
            JsonDocument belge;
            try
            {
                belge = JsonDocument.Parse(json ?? "");
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Çeviri servisinden anlaşılamayan bir yanıt geldi.", ex);
            }

            using (belge)
            {
                JsonElement kok = belge.RootElement;
                if (kok.ValueKind != JsonValueKind.Object)
                {
                    throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Çeviri servisinden beklenmeyen bir yanıt geldi.");
                }

                int durum = (int)Sayi(kok, "responseStatus", 0);
                bool kotaBitti = kok.TryGetProperty("quotaFinished", out JsonElement kota) && kota.ValueKind == JsonValueKind.True;
                string detay = Yazi(kok, "responseDetails");
                string ceviri = "";
                double kalite = 0;
                if (kok.TryGetProperty("responseData", out JsonElement veri) && veri.ValueKind == JsonValueKind.Object)
                {
                    ceviri = Yazi(veri, "translatedText");
                    kalite = Sayi(veri, "match", 0);
                }

                if (kotaBitti || durum == 429 || ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                {
                    throw new CeviriHatasi(CeviriHataTuru.SinirAsildi,
                        "Bugünkü ücretsiz çeviri sınırı doldu (günde yaklaşık 5.000 karakter). Yarın tekrar deneyebilirsiniz.");
                }
                if (durum != 200)
                {
                    throw new CeviriHatasi(CeviriHataTuru.Servis, HataMesajiniCevir(ceviri.Length > 0 ? ceviri : detay));
                }

                ceviri = Temizle(ceviri, sorgu);
                if (!HarfVar(ceviri) && HarfVar(sorgu))
                {
                    string yedek = YedekCeviriBul(kok, sorgu, out double yedekKalite);
                    if (yedek == null)
                    {
                        throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Çeviri servisi bu metin için bir çeviri bulamadı.");
                    }
                    ceviri = yedek;
                    kalite = yedekKalite;
                }
                if (ceviri.Length == 0)
                {
                    throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Çeviri servisi boş bir sonuç döndürdü.");
                }

                return new CeviriSonucu(ceviri, Math.Max(0, Math.Min(1, kalite)), OnerileriOku(kok, ceviri, sorgu));
            }
        }

        private static List<CeviriOnerisi> OnerileriOku(JsonElement kok, string anaCeviri, string sorgu)
        {
            List<CeviriOnerisi> oneriler = new List<CeviriOnerisi>();
            if (!kok.TryGetProperty("matches", out JsonElement eslesmeler) || eslesmeler.ValueKind != JsonValueKind.Array)
            {
                return oneriler;
            }

            HashSet<string> gorulenler = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase) { anaCeviri };
            foreach (JsonElement eslesme in eslesmeler.EnumerateArray())
            {
                if (eslesme.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }
                string metin = Temizle(Yazi(eslesme, "translation"), sorgu);
                double eslesmeOrani = Math.Max(0, Math.Min(1, Sayi(eslesme, "match", 0)));
                bool ayniCumle = sorgu != null && Sadelestir(WebUtility.HtmlDecode(Yazi(eslesme, "segment"))) == Sadelestir(sorgu);
                if (!HarfVar(metin) || (!ayniCumle && eslesmeOrani < GuvenilirEslesme) || !gorulenler.Add(metin))
                {
                    continue;
                }
                oneriler.Add(new CeviriOnerisi(metin, eslesmeOrani));
            }
            return oneriler.OrderByDescending(o => o.Kalite).Take(EnFazlaOneri).ToList();
        }

        private static string YedekCeviriBul(JsonElement kok, string sorgu, out double kalite)
        {
            kalite = 0;
            if (!kok.TryGetProperty("matches", out JsonElement eslesmeler) || eslesmeler.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            string enIyi = null;
            double enIyiOran = -1;
            foreach (JsonElement eslesme in eslesmeler.EnumerateArray())
            {
                if (eslesme.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }
                string metin = Temizle(Yazi(eslesme, "translation"), sorgu);
                bool ayniCumle = Sadelestir(WebUtility.HtmlDecode(Yazi(eslesme, "segment"))) == Sadelestir(sorgu);
                double oran = Sayi(eslesme, "match", 0);
                if (HarfVar(metin) && ayniCumle && oran > enIyiOran)
                {
                    enIyi = metin;
                    enIyiOran = oran;
                }
            }
            kalite = Math.Max(0, enIyiOran);
            return enIyi;
        }

        private static string Temizle(string metin, string sorgu)
        {
            metin = WebUtility.HtmlDecode(metin ?? "").Trim();
            if (sorgu != null && sorgu.IndexOf('"') < 0)
            {
                metin = metin.Trim('"', ' ');
            }
            return metin;
        }

        private static bool HarfVar(string metin)
        {
            return (metin ?? "").Any(char.IsLetterOrDigit);
        }

        private static string Sadelestir(string metin)
        {
            StringBuilder sade = new StringBuilder();
            foreach (char harf in (metin ?? "").ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(harf))
                {
                    sade.Append(harf);
                }
            }
            return sade.ToString();
        }

        public static string HataMesajiniCevir(string mesaj)
        {
            string buyuk = (mesaj ?? "").ToUpperInvariant();
            if (buyuk.Contains("DISTINCT LANGUAGES"))
            {
                return "Kaynak ve hedef dil birbirinden farklı olmalı.";
            }
            if (buyuk.Contains("INVALID") && buyuk.Contains("LANGUAGE"))
            {
                return "Seçilen dil çifti çeviri servisi tarafından desteklenmiyor.";
            }
            if (buyuk.Contains("LENGTH LIMIT"))
            {
                return "Metin çeviri servisi için çok uzun.";
            }
            return string.IsNullOrWhiteSpace(mesaj) ? "Çeviri servisi bir hata döndürdü." : "Çeviri servisi hata döndürdü: " + mesaj;
        }

        private static string Yazi(JsonElement nesne, string ad)
        {
            if (!nesne.TryGetProperty(ad, out JsonElement deger))
            {
                return "";
            }
            if (deger.ValueKind == JsonValueKind.String)
            {
                return deger.GetString() ?? "";
            }
            return deger.ValueKind == JsonValueKind.Number ? deger.GetRawText() : "";
        }

        private static double Sayi(JsonElement nesne, string ad, double varsayilan)
        {
            if (!nesne.TryGetProperty(ad, out JsonElement deger))
            {
                return varsayilan;
            }
            if (deger.ValueKind == JsonValueKind.Number && deger.TryGetDouble(out double sayi))
            {
                return sayi;
            }
            if (deger.ValueKind == JsonValueKind.String &&
                double.TryParse(deger.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double yazidanSayi))
            {
                return yazidanSayi;
            }
            return varsayilan;
        }
    }
}
