using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public class SozlukServisi
    {
        public const string VarsayilanAdres = "https://api.dictionaryapi.dev/api/v2/entries/en/";
        private static readonly TimeSpan ZamanAsimi = TimeSpan.FromSeconds(15);
        private static readonly Regex GecerliKelime = new Regex(@"^[A-Za-z][A-Za-z '\-]{0,39}$");
        private static readonly HttpClient Istemci = IstemciOlustur();
        private readonly string servisAdresi;

        public SozlukServisi(string servisAdresi = VarsayilanAdres)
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

        public static bool KelimeGecerliMi(string kelime)
        {
            return GecerliKelime.IsMatch((kelime ?? "").Trim());
        }

        public async Task<SozlukSonucu> AraAsync(string kelime, CancellationToken iptal)
        {
            kelime = (kelime ?? "").Trim();
            if (!KelimeGecerliMi(kelime))
            {
                throw new ArgumentException("Sözlükte aramak için İngilizce harflerden oluşan tek bir kelime yazın (en fazla 40 harf).");
            }

            using (CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            {
                sure.CancelAfter(ZamanAsimi);
                try
                {
                    using (HttpResponseMessage yanit = await Istemci.GetAsync(servisAdresi + Uri.EscapeDataString(kelime.ToLowerInvariant()), sure.Token))
                    {
                        string govde = await yanit.Content.ReadAsStringAsync(sure.Token);
                        if (yanit.StatusCode == HttpStatusCode.NotFound)
                        {
                            return new SozlukSonucu(kelime, "");
                        }
                        if ((int)yanit.StatusCode == 429)
                        {
                            throw new CeviriHatasi(CeviriHataTuru.SinirAsildi, "Sözlük servisine kısa sürede çok fazla istek gönderildi. Biraz bekleyip tekrar deneyin.");
                        }
                        if (!yanit.IsSuccessStatusCode)
                        {
                            throw new CeviriHatasi(CeviriHataTuru.Servis, "Sözlük servisi şu an yanıt vermiyor (HTTP " + (int)yanit.StatusCode + ").");
                        }
                        return SozlukCozucu.Coz(govde, kelime);
                    }
                }
                catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new CeviriHatasi(CeviriHataTuru.ZamanAsimi, "Sözlük servisi " + (int)ZamanAsimi.TotalSeconds + " saniye içinde yanıt vermedi.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new CeviriHatasi(CeviriHataTuru.BaglantiYok, "Sözlük servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
                }
            }
        }
    }
}
