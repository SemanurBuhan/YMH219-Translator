using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Speech.Synthesis;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public class SesliOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici;
        private readonly string kullanilamamaNedeni;
        private Prompt aktifIstem;

        public event EventHandler OkumaBitti;

        public SesliOkuyucu()
        {
            try
            {
                sentezleyici = new SpeechSynthesizer();
                sentezleyici.SetOutputToDefaultAudioDevice();
                sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
            }
            catch (Exception ex) when (ex is PlatformNotSupportedException || ex is InvalidOperationException || ex is Win32Exception)
            {
                sentezleyici = null;
                kullanilamamaNedeni = "Bu bilgisayarda konuşma servisi açılamadı: " + ex.Message;
            }
        }

        public bool Okuyor { get; private set; }
        public object Sahip { get; private set; }

        public string SesBul(string dilKodu)
        {
            if (sentezleyici == null || string.IsNullOrEmpty(dilKodu))
            {
                return null;
            }

            string dil = dilKodu.Split('-')[0];
            foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
            {
                if (ses.Enabled && string.Equals(ses.VoiceInfo.Culture.TwoLetterISOLanguageName, dil, StringComparison.OrdinalIgnoreCase))
                {
                    return ses.VoiceInfo.Name;
                }
            }
            return null;
        }

        public List<string> YukluSesDilleri()
        {
            List<string> diller = new List<string>();
            if (sentezleyici == null)
            {
                return diller;
            }

            foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
            {
                if (!ses.Enabled)
                {
                    continue;
                }
                Dil dil = DilListesi.Bul(ses.VoiceInfo.Culture.TwoLetterISOLanguageName);
                string ad = dil != null ? dil.Ad : ses.VoiceInfo.Culture.DisplayName;
                if (!diller.Contains(ad))
                {
                    diller.Add(ad);
                }
            }
            return diller;
        }

        public void Oku(string metin, Dil dil, object sahip)
        {
            if (sentezleyici == null)
            {
                throw new InvalidOperationException(kullanilamamaNedeni);
            }
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new InvalidOperationException("Okunacak bir metin yok.");
            }

            string ses = SesBul(dil.Kod);
            if (ses == null)
            {
                List<string> yukluDiller = YukluSesDilleri();
                string yuklu = yukluDiller.Count > 0
                    ? "Bu bilgisayarda okunabilen diller: " + string.Join(", ", yukluDiller) + "\n\n"
                    : "";
                throw new InvalidOperationException("Bu bilgisayarda " + dil.Ad + " için yüklü bir okuma sesi yok.\n\n" + yuklu +
                    "Başka bir dilin sesini Windows Ayarlar > Zaman ve dil > Konuşma bölümünden ekleyebilirsiniz.");
            }

            Durdur();
            sentezleyici.SelectVoice(ses);
            Okuyor = true;
            Sahip = sahip;
            aktifIstem = sentezleyici.SpeakAsync(metin);
        }

        public void Durdur()
        {
            if (sentezleyici != null && Okuyor)
            {
                sentezleyici.SpeakAsyncCancelAll();
            }
        }

        private void Sentezleyici_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (e.Prompt != aktifIstem)
            {
                return;
            }
            Okuyor = false;
            Sahip = null;
            aktifIstem = null;
            OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            if (sentezleyici != null)
            {
                sentezleyici.SpeakCompleted -= Sentezleyici_SpeakCompleted;
                sentezleyici.SpeakAsyncCancelAll();
                sentezleyici.Dispose();
            }
        }
    }
}
