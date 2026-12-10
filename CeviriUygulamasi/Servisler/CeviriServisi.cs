using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public class CeviriServisi
    {
        public const int EnFazlaBayt = 500;
        public const string VarsayilanAdres = "https://api.mymemory.translated.net/get";
        private static readonly TimeSpan ZamanAsimi = TimeSpan.FromSeconds(15);
        private static readonly HttpClient Istemci = IstemciOlustur();
        private readonly string servisAdresi;

        public CeviriServisi(string servisAdresi = VarsayilanAdres)
        {
            this.servisAdresi = servisAdresi;
        }

        private static HttpClient IstemciOlustur()
        {
            HttpClient istemci = new HttpClient();
            istemci.Timeout = Timeout.InfiniteTimeSpan;
            istemci.DefaultRequestHeaders.UserAgent.ParseAdd("CeviriUygulamasi/1.0");
            return istemci;
        }

        public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil, CancellationToken iptal)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));
            }
            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
            {
                throw new CeviriHatasi(CeviriHataTuru.Servis, "Kaynak ve hedef dil birbirinden farklı olmalı.");
            }

            List<MetinParcasi> parcalar = MetinParcalayici.Parcala(metin, EnFazlaBayt);
            if (parcalar.Count == 1)
            {
                return await ParcaCevirAsync(parcalar[0].Metin, kaynakDil, hedefDil, iptal);
            }

            StringBuilder birlesik = new StringBuilder();
            double toplamKalite = 0;
            foreach (MetinParcasi parca in parcalar)
            {
                CeviriSonucu sonuc = await ParcaCevirAsync(parca.Metin, kaynakDil, hedefDil, iptal);
                birlesik.Append(sonuc.Metin).Append(parca.Ayirici);
                toplamKalite += sonuc.Kalite;
            }
            return new CeviriSonucu(birlesik.ToString().Trim(), toplamKalite / parcalar.Count, null, parcalar.Count);
        }

        private async Task<CeviriSonucu> ParcaCevirAsync(string metin, string kaynakDil, string hedefDil, CancellationToken iptal)
        {
            string adres = servisAdresi + "?q=" + Uri.EscapeDataString(metin) +
                "&langpair=" + Uri.EscapeDataString(kaynakDil + "|" + hedefDil);

            using (CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            {
                sure.CancelAfter(ZamanAsimi);
                try
                {
                    using (HttpResponseMessage yanit = await Istemci.GetAsync(adres, sure.Token))
                    {
                        if ((int)yanit.StatusCode == 429)
                        {
                            throw new CeviriHatasi(CeviriHataTuru.SinirAsildi,
                                "Çeviri servisine çok fazla istek gönderildi ya da günlük sınır doldu. Biraz sonra tekrar deneyin.");
                        }

                        string govde = await yanit.Content.ReadAsStringAsync(sure.Token);
                        if (!yanit.IsSuccessStatusCode && !govde.TrimStart().StartsWith("{"))
                        {
                            throw new CeviriHatasi(CeviriHataTuru.Servis,
                                "Çeviri servisi şu an yanıt vermiyor (HTTP " + (int)yanit.StatusCode + "). Biraz sonra tekrar deneyin.");
                        }
                        return MyMemoryCozucu.Coz(govde, metin);
                    }
                }
                catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new CeviriHatasi(CeviriHataTuru.ZamanAsimi,
                        "Çeviri servisi " + (int)ZamanAsimi.TotalSeconds + " saniye içinde yanıt vermedi. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new CeviriHatasi(CeviriHataTuru.BaglantiYok,
                        "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
                }
            }
        }
    }
}
