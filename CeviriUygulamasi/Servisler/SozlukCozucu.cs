using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public static class SozlukCozucu
    {
        private const int TurBasinaEnFazlaTanim = 4;
        private const int EnFazlaEsAnlamli = 12;

        public static SozlukSonucu Coz(string json, string arananKelime)
        {
            JsonDocument belge;
            try
            {
                belge = JsonDocument.Parse(json ?? "");
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Sözlük servisinden anlaşılamayan bir yanıt geldi.", ex);
            }

            using (belge)
            {
                JsonElement kok = belge.RootElement;
                if (kok.ValueKind == JsonValueKind.Object)
                {
                    return new SozlukSonucu(arananKelime, "");
                }
                if (kok.ValueKind != JsonValueKind.Array || kok.GetArrayLength() == 0)
                {
                    throw new CeviriHatasi(CeviriHataTuru.GecersizYanit, "Sözlük servisinden beklenmeyen bir yanıt geldi.");
                }

                JsonElement ilk = kok[0];
                SozlukSonucu sonuc = new SozlukSonucu(Yazi(ilk, "word", arananKelime), OkunusBul(kok));
                Dictionary<string, KelimeAnlami> turler = new Dictionary<string, KelimeAnlami>(StringComparer.OrdinalIgnoreCase);
                HashSet<string> esAnlamlilar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (JsonElement kayit in kok.EnumerateArray())
                {
                    if (!kayit.TryGetProperty("meanings", out JsonElement anlamlar) || anlamlar.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }
                    foreach (JsonElement anlam in anlamlar.EnumerateArray())
                    {
                        string tur = Yazi(anlam, "partOfSpeech", "diğer");
                        KelimeAnlami kelimeAnlami;
                        if (!turler.TryGetValue(tur, out kelimeAnlami))
                        {
                            kelimeAnlami = new KelimeAnlami(tur);
                            turler[tur] = kelimeAnlami;
                            sonuc.Anlamlar.Add(kelimeAnlami);
                        }

                        if (anlam.TryGetProperty("definitions", out JsonElement tanimlar) && tanimlar.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement tanim in tanimlar.EnumerateArray())
                            {
                                string metin = Yazi(tanim, "definition", "");
                                if (metin.Length > 0 && kelimeAnlami.Tanimlar.Count < TurBasinaEnFazlaTanim)
                                {
                                    kelimeAnlami.Tanimlar.Add(new KelimeTanimi(metin, Yazi(tanim, "example", "")));
                                }
                                EsAnlamlilariEkle(tanim, esAnlamlilar, sonuc);
                            }
                        }
                        EsAnlamlilariEkle(anlam, esAnlamlilar, sonuc);
                    }
                }

                sonuc.Anlamlar.RemoveAll(a => a.Tanimlar.Count == 0);
                return sonuc;
            }
        }

        private static string OkunusBul(JsonElement kok)
        {
            foreach (JsonElement kayit in kok.EnumerateArray())
            {
                string okunus = Yazi(kayit, "phonetic", "");
                if (okunus.Length > 0)
                {
                    return okunus;
                }
                if (kayit.TryGetProperty("phonetics", out JsonElement okunuslar) && okunuslar.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement oge in okunuslar.EnumerateArray())
                    {
                        okunus = Yazi(oge, "text", "");
                        if (okunus.Length > 0)
                        {
                            return okunus;
                        }
                    }
                }
            }
            return "";
        }

        private static void EsAnlamlilariEkle(JsonElement nesne, HashSet<string> gorulenler, SozlukSonucu sonuc)
        {
            if (!nesne.TryGetProperty("synonyms", out JsonElement liste) || liste.ValueKind != JsonValueKind.Array)
            {
                return;
            }
            foreach (JsonElement oge in liste.EnumerateArray())
            {
                if (sonuc.EsAnlamlilar.Count >= EnFazlaEsAnlamli)
                {
                    return;
                }
                string kelime = oge.ValueKind == JsonValueKind.String ? (oge.GetString() ?? "").Trim() : "";
                if (kelime.Length > 0 && !kelime.Equals(sonuc.Kelime, StringComparison.OrdinalIgnoreCase) && gorulenler.Add(kelime))
                {
                    sonuc.EsAnlamlilar.Add(kelime);
                }
            }
        }

        private static string Yazi(JsonElement nesne, string ad, string varsayilan)
        {
            if (nesne.ValueKind == JsonValueKind.Object && nesne.TryGetProperty(ad, out JsonElement deger) && deger.ValueKind == JsonValueKind.String)
            {
                return (deger.GetString() ?? varsayilan).Trim();
            }
            return varsayilan;
        }
    }
}
