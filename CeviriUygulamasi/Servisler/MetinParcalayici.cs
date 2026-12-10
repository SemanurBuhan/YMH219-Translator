using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public static class MetinParcalayici
    {
        private static readonly Regex CumleBolucu = new Regex(@".+?(?:[.!?…]+(?=\s|$)|\n|$)\s*", RegexOptions.Singleline);

        public static int BaytSayisi(string metin)
        {
            return Encoding.UTF8.GetByteCount(metin ?? "");
        }

        public static List<MetinParcasi> Parcala(string metin, int enFazlaBayt)
        {
            List<MetinParcasi> parcalar = new List<MetinParcasi>();
            metin = (metin ?? "").Trim();
            if (metin.Length == 0)
            {
                return parcalar;
            }
            if (BaytSayisi(metin) <= enFazlaBayt)
            {
                parcalar.Add(new MetinParcasi(metin, ""));
                return parcalar;
            }

            List<string> birimler = new List<string>();
            foreach (Match cumle in CumleBolucu.Matches(metin))
            {
                if (BaytSayisi(cumle.Value.Trim()) <= enFazlaBayt)
                {
                    birimler.Add(cumle.Value);
                }
                else
                {
                    birimler.AddRange(KelimelereBol(cumle.Value, enFazlaBayt));
                }
            }

            StringBuilder birikim = new StringBuilder();
            foreach (string birim in birimler)
            {
                if (birikim.Length > 0 && BaytSayisi((birikim + birim).Trim()) > enFazlaBayt)
                {
                    Ekle(parcalar, birikim.ToString());
                    birikim.Clear();
                }
                birikim.Append(birim);
            }
            if (birikim.Length > 0)
            {
                Ekle(parcalar, birikim.ToString());
            }
            return parcalar;
        }

        private static IEnumerable<string> KelimelereBol(string cumle, int enFazlaBayt)
        {
            List<string> sonuc = new List<string>();
            StringBuilder birikim = new StringBuilder();
            foreach (Match kelime in Regex.Matches(cumle, @"\S+\s*"))
            {
                string parca = kelime.Value;
                if (BaytSayisi(parca.Trim()) > enFazlaBayt)
                {
                    if (birikim.Length > 0)
                    {
                        sonuc.Add(birikim.ToString());
                        birikim.Clear();
                    }
                    sonuc.AddRange(HarflereBol(parca, enFazlaBayt));
                    continue;
                }
                if (birikim.Length > 0 && BaytSayisi((birikim + parca).Trim()) > enFazlaBayt)
                {
                    sonuc.Add(birikim.ToString());
                    birikim.Clear();
                }
                birikim.Append(parca);
            }
            if (birikim.Length > 0)
            {
                sonuc.Add(birikim.ToString());
            }
            return sonuc;
        }

        private static IEnumerable<string> HarflereBol(string kelime, int enFazlaBayt)
        {
            List<string> sonuc = new List<string>();
            StringBuilder birikim = new StringBuilder();
            foreach (char harf in kelime)
            {
                if (BaytSayisi(birikim.ToString() + harf) > enFazlaBayt)
                {
                    sonuc.Add(birikim.ToString());
                    birikim.Clear();
                }
                birikim.Append(harf);
            }
            if (birikim.Length > 0)
            {
                sonuc.Add(birikim.ToString());
            }
            return sonuc;
        }

        private static void Ekle(List<MetinParcasi> parcalar, string ham)
        {
            string temiz = ham.Trim();
            if (temiz.Length == 0)
            {
                return;
            }
            string ayirici = ham.Substring(ham.TrimEnd().Length);
            ayirici = ayirici.Contains("\n") ? Environment.NewLine : ayirici.Length > 0 ? " " : "";
            parcalar.Add(new MetinParcasi(temiz, ayirici));
        }
    }
}
