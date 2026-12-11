using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public class GecmisDeposu
    {
        public const int EnFazlaKayit = 500;
        private static readonly TimeSpan BirlestirmeSuresi = TimeSpan.FromSeconds(60);

        private readonly string dosyaYolu;
        private readonly List<GecmisKaydi> kayitlar;

        public event EventHandler Degisti;

        public GecmisDeposu(string dosyaYolu = null)
        {
            this.dosyaYolu = dosyaYolu ?? Path.Combine(AyarDeposu.UygulamaKlasoru, "gecmis.json");
            kayitlar = Yukle();
        }

        public string Uyari { get; private set; }
        public int Sayi => kayitlar.Count;
        public IReadOnlyList<GecmisKaydi> Tumu => kayitlar;

        private List<GecmisKaydi> Yukle()
        {
            try
            {
                return GecmisDosyasi.Oku(dosyaYolu)
                    .Where(k => k != null && !string.IsNullOrEmpty(k.KaynakMetin))
                    .OrderByDescending(k => k.Tarih)
                    .ToList();
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
            {
                try
                {
                    File.Copy(dosyaYolu, Path.ChangeExtension(dosyaYolu, ".bozuk.json"), true);
                }
                catch (Exception kopyaHatasi) when (kopyaHatasi is IOException || kopyaHatasi is UnauthorizedAccessException)
                {
                }
                Uyari = "Geçmiş dosyası okunamadı, boş bir geçmişle başlandı. Eski dosyanın bir kopyası gecmis.bozuk.json olarak saklandı.";
                return new List<GecmisKaydi>();
            }
        }

        public GecmisKaydi Ekle(string kaynakDil, string hedefDil, string kaynakMetin, string ceviriMetni)
        {
            kaynakMetin = (kaynakMetin ?? "").Trim();
            GecmisKaydi son = kayitlar.FirstOrDefault();
            bool ayniDiller = son != null && son.KaynakDil == kaynakDil && son.HedefDil == hedefDil;

            if (ayniDiller && DateTime.Now - son.Tarih < BirlestirmeSuresi &&
                (kaynakMetin.StartsWith(son.KaynakMetin, StringComparison.CurrentCultureIgnoreCase) ||
                 son.KaynakMetin.StartsWith(kaynakMetin, StringComparison.CurrentCultureIgnoreCase)))
            {
                son.KaynakMetin = kaynakMetin;
                son.CeviriMetni = ceviriMetni;
                son.Tarih = DateTime.Now;
                Kaydet();
                return son;
            }

            GecmisKaydi ayni = kayitlar.FirstOrDefault(k => k.KaynakDil == kaynakDil && k.HedefDil == hedefDil &&
                string.Equals(k.KaynakMetin, kaynakMetin, StringComparison.CurrentCultureIgnoreCase));
            if (ayni != null)
            {
                kayitlar.Remove(ayni);
                ayni.CeviriMetni = ceviriMetni;
                ayni.Tarih = DateTime.Now;
                kayitlar.Insert(0, ayni);
                Kaydet();
                return ayni;
            }

            GecmisKaydi yeni = new GecmisKaydi
            {
                KaynakDil = kaynakDil,
                HedefDil = hedefDil,
                KaynakMetin = kaynakMetin,
                CeviriMetni = ceviriMetni,
                Tarih = DateTime.Now
            };
            kayitlar.Insert(0, yeni);

            while (kayitlar.Count > EnFazlaKayit)
            {
                GecmisKaydi eski = kayitlar.LastOrDefault(k => !k.Favori) ?? kayitlar[kayitlar.Count - 1];
                kayitlar.Remove(eski);
            }
            Kaydet();
            return yeni;
        }

        public void CeviriyiGuncelle(GecmisKaydi kayit, string yeniCeviri)
        {
            if (kayit == null || !kayitlar.Contains(kayit))
            {
                return;
            }
            kayit.CeviriMetni = yeniCeviri;
            Kaydet();
        }

        public void FavoriDegistir(GecmisKaydi kayit)
        {
            if (kayit == null || !kayitlar.Contains(kayit))
            {
                return;
            }
            kayit.Favori = !kayit.Favori;
            Kaydet();
        }

        public void Sil(GecmisKaydi kayit)
        {
            if (kayit != null && kayitlar.Remove(kayit))
            {
                Kaydet();
            }
        }

        public void Temizle()
        {
            kayitlar.Clear();
            Kaydet();
        }

        public bool IcindeMi(GecmisKaydi kayit)
        {
            return kayit != null && kayitlar.Contains(kayit);
        }

        public List<GecmisKaydi> Ara(string aranan, bool sadeceFavoriler)
        {
            aranan = (aranan ?? "").Trim();
            return kayitlar.Where(k =>
                    (!sadeceFavoriler || k.Favori) &&
                    (aranan.Length == 0 ||
                     (k.KaynakMetin ?? "").IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                     (k.CeviriMetni ?? "").IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0))
                .ToList();
        }

        private void Kaydet()
        {
            try
            {
                GecmisDosyasi.Yaz(dosyaYolu, kayitlar);
                Uyari = null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Uyari = "Geçmiş dosyaya kaydedilemedi: " + ex.Message;
            }
            Degisti?.Invoke(this, EventArgs.Empty);
        }
    }
}
