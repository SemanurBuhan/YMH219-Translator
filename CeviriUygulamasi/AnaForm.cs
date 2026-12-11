using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;
using CeviriUygulamasi.Kontroller;
using CeviriUygulamasi.Modeller;
using CeviriUygulamasi.Servisler;

namespace CeviriUygulamasi
{
    public partial class AnaForm : Form
    {
        private const int EnFazlaKarakter = 500;

        private readonly ToolTip ipucu = new ToolTip();
        private readonly ContextMenuStrip dilMenusu = new ContextMenuStrip();
        private readonly List<CipButon> hizliDilCipleri = new List<CipButon>();
        private static readonly Color FavoriRengi = Color.FromArgb(234, 163, 0);

        private readonly CeviriServisi ceviriServisi = new CeviriServisi();
        private readonly GecmisDeposu gecmis = new GecmisDeposu();
        private readonly SozlukServisi sozlukServisi = new SozlukServisi();
        private readonly SesliOkuyucu okuyucu = new SesliOkuyucu();
        private CancellationTokenSource sozlukIptali;
        private SozlukSonucu sonSozlukSonucu;
        private GecmisKaydi aktifKayit;
        private readonly System.Windows.Forms.Timer yazmaZamanlayici = new System.Windows.Forms.Timer();
        private CancellationTokenSource ceviriIptali;
        private Dil kaynakDil;
        private Dil hedefDil;
        private DilButonu menuSahibi;

        public AnaForm()
        {
            InitializeComponent();
            ArayuzuHazirla();

            navCeviri.Click += NavButon_Click;
            navSozluk.Click += NavButon_Click;
            navGecmis.Click += NavButon_Click;
            dilKaynak.Click += DilButonu_Click;
            dilHedef.Click += DilButonu_Click;
            btnDegistir.Click += BtnDegistir_Click;
            txtKaynak.TextChanged += TxtKaynak_TextChanged;
            btnYapistir.Click += BtnYapistir_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKopyala.Click += BtnKopyala_Click;
            btnCevir.Click += BtnCevir_Click;
            txtKaynak.KeyDown += TxtKaynak_KeyDown;
            chkOtomatik.CheckedChanged += ChkOtomatik_CheckedChanged;
            yazmaZamanlayici.Tick += YazmaZamanlayici_Tick;
            NetworkChange.NetworkAvailabilityChanged += Ag_DurumDegisti;
            FormClosed += AnaForm_FormClosed;
            Shown += AnaForm_Shown;

            btnFavori.Click += BtnFavori_Click;
            gecmis.Degisti += (s, e) => GecmisiListele();
            kutuGecmisAra.MetinDegisti += (s, e) => GecmisiListele();
            chkFavoriler.CheckedChanged += (s, e) => GecmisiListele();
            lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;
            lstGecmis.DoubleClick += BtnDetayAc_Click;
            lstGecmis.KeyDown += LstGecmis_KeyDown;
            btnDetayAc.Click += BtnDetayAc_Click;
            btnDetayFavori.Click += BtnDetayFavori_Click;
            btnDetaySil.Click += BtnDetaySil_Click;
            btnGecmisTemizle.Click += BtnGecmisTemizle_Click;
            btnDisaAktar.Click += BtnDisaAktar_Click;

            okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
            btnKaynakDinle.Click += (s, e) => SesliOku(btnKaynakDinle, txtKaynak.Text, kaynakDil);
            btnHedefDinle.Click += (s, e) => SesliOku(btnHedefDinle, txtHedef.Text, hedefDil);
            btnDetayDinle.Click += BtnDetayDinle_Click;
            btnKelimeDinle.Click += (s, e) => SesliOku(btnKelimeDinle, sonSozlukSonucu?.Kelime, DilListesi.Bul("en"));

            btnAra.Click += (s, e) => _ = SozlukteAraAsync(kutuKelime.Metin);
            kutuKelime.AramaIstendi += (s, e) => _ = SozlukteAraAsync(kutuKelime.Metin);
            cmbSozlukDil.SelectedIndexChanged += CmbSozlukDil_SelectedIndexChanged;
        }

        private void AnaForm_Shown(object sender, EventArgs e)
        {
            GecmisiListele();
            if (gecmis.Uyari != null)
            {
                MessageBox.Show(gecmis.Uyari, "Geçmiş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            PencereStili.Uygula(Handle, Tema.Arkaplan);
        }

        private void ArayuzuHazirla()
        {
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch (ArgumentException)
            {
            }

            lblLogo.Font = Tema.IkonFontu(20f);
            dilMenusu.Renderer = new MenuCizici();
            dilMenusu.Font = new Font("Segoe UI", 10f);
            dilMenusu.ShowImageMargin = false;
            dilMenusu.ShowCheckMargin = true;

            txtKaynak.MaxLength = EnFazlaKarakter;
            halkaKarakter.EnFazla = EnFazlaKarakter;
            lblKalite.AutoEllipsis = true;
            yazmaZamanlayici.Interval = 900;
            prgKullanim.Maximum = KullanimSayaci.GunlukSinir;

            lblAlternatifBos.BringToFront();
            lblAnlamBos.BringToFront();
            lblGecmisBos.BringToFront();

            HizliDilleriOlustur();
            SozlukDilleriniDoldur();
            IpuclariniAyarla();
            KaynakDiliSec(DilListesi.Bul(AyarDeposu.Oku("KaynakDil") ?? "en") ?? DilListesi.Bul("en"));
            HedefDiliSec(DilListesi.Bul(AyarDeposu.Oku("HedefDil") ?? "tr") ?? DilListesi.Bul("tr"));
            KarakterSayaciniGuncelle();
            BaglantiDurumunuGoster(NetworkInterface.GetIsNetworkAvailable());
            KullanimiGoster();
        }

        private void IpuclariniAyarla()
        {
            ipucu.SetToolTip(btnCevir, "Çevir (Ctrl + Enter)");
            ipucu.SetToolTip(btnYapistir, "Panodan yapıştır");
            ipucu.SetToolTip(btnKaynakDinle, "Metni sesli oku");
            ipucu.SetToolTip(btnTemizle, "Metni temizle");
            ipucu.SetToolTip(btnDegistir, "Dilleri değiştir");
            ipucu.SetToolTip(btnKopyala, "Çeviriyi kopyala");
            ipucu.SetToolTip(btnHedefDinle, "Çeviriyi sesli oku");
            ipucu.SetToolTip(btnFavori, "Favorilere ekle");
            ipucu.SetToolTip(btnDetayAc, "Çeviri sayfasında aç (Enter)");
            ipucu.SetToolTip(cmbSozlukDil, "Kelimenin hangi dile çevrileceğini seçin");
            ipucu.SetToolTip(btnDetayFavori, "Favori");
            ipucu.SetToolTip(btnDetayDinle, "Çeviriyi sesli oku");
            ipucu.SetToolTip(btnDetaySil, "Kaydı sil");
        }

        private void HizliDilleriOlustur()
        {
            foreach (Dil dil in DilListesi.Populer)
            {
                CipButon cip = new CipButon();
                cip.Text = dil.Ad;
                cip.Tag = dil;
                cip.Click += HizliDil_Click;
                hizliDilCipleri.Add(cip);
                flowHizliDiller.Controls.Add(cip);
            }
        }

        private void NavButon_Click(object sender, EventArgs e)
        {
            SayfaGoster((NavButon)sender);
        }

        private void SayfaGoster(NavButon secilen)
        {
            navCeviri.Secili = secilen == navCeviri;
            navSozluk.Secili = secilen == navSozluk;
            navGecmis.Secili = secilen == navGecmis;
            pnlCeviri.Visible = secilen == navCeviri;
            pnlSozluk.Visible = secilen == navSozluk;
            pnlGecmis.Visible = secilen == navGecmis;
        }

        private void DurumYaz(string metin)
        {
            lblDurum.Text = metin;
        }

        private void DilButonu_Click(object sender, EventArgs e)
        {
            menuSahibi = (DilButonu)sender;
            Dil secili = menuSahibi == dilKaynak ? kaynakDil : hedefDil;

            dilMenusu.Items.Clear();
            dilMenusu.Items.Add(BaslikOgesi("Sık kullanılanlar"));
            foreach (Dil dil in DilListesi.Populer)
            {
                dilMenusu.Items.Add(DilOgesi(dil, secili));
            }
            dilMenusu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem digerleri = new ToolStripMenuItem("Diğer diller");
            digerleri.Padding = new Padding(0, 4, 0, 4);
            digerleri.DropDown.Renderer = dilMenusu.Renderer;
            digerleri.DropDown.Font = dilMenusu.Font;
            ((ToolStripDropDownMenu)digerleri.DropDown).ShowImageMargin = false;
            ((ToolStripDropDownMenu)digerleri.DropDown).ShowCheckMargin = true;
            foreach (Dil dil in DilListesi.Digerleri)
            {
                digerleri.DropDownItems.Add(DilOgesi(dil, secili));
            }
            dilMenusu.Items.Add(digerleri);

            dilMenusu.Show(menuSahibi, new Point(0, menuSahibi.Height + Tema.Olcekle(menuSahibi, 4)));
        }

        private ToolStripMenuItem BaslikOgesi(string metin)
        {
            ToolStripMenuItem oge = new ToolStripMenuItem(metin);
            oge.Enabled = false;
            oge.Font = new Font("Segoe UI Semibold", 8.5f);
            return oge;
        }

        private ToolStripMenuItem DilOgesi(Dil dil, Dil secili)
        {
            ToolStripMenuItem oge = new ToolStripMenuItem(dil.Ad);
            oge.Tag = dil;
            oge.Checked = secili != null && secili.Kod == dil.Kod;
            oge.ShortcutKeyDisplayString = dil.KisaKod;
            oge.Padding = new Padding(0, 4, 0, 4);
            oge.Click += DilOgesi_Click;
            return oge;
        }

        private void DilOgesi_Click(object sender, EventArgs e)
        {
            Dil dil = (Dil)((ToolStripMenuItem)sender).Tag;
            if (menuSahibi == dilKaynak)
            {
                KaynakDiliSec(dil);
            }
            else
            {
                HedefDiliSec(dil);
            }
            DilDegistiktenSonraCevir();
        }

        private void HizliDil_Click(object sender, EventArgs e)
        {
            HedefDiliSec((Dil)((CipButon)sender).Tag);
            DilDegistiktenSonraCevir();
        }

        private void KaynakDiliSec(Dil dil)
        {
            if (dil == null)
            {
                return;
            }
            if (hedefDil != null && dil.Kod == hedefDil.Kod)
            {
                hedefDil = kaynakDil;
            }
            kaynakDil = dil;
            DilleriGoster();
        }

        private void HedefDiliSec(Dil dil)
        {
            if (dil == null)
            {
                return;
            }
            if (kaynakDil != null && dil.Kod == kaynakDil.Kod)
            {
                kaynakDil = hedefDil;
            }
            hedefDil = dil;
            DilleriGoster();
        }

        private void DilleriGoster()
        {
            if (kaynakDil != null)
            {
                dilKaynak.DilAdi = kaynakDil.Ad;
                dilKaynak.DilKodu = kaynakDil.KisaKod;
            }
            if (hedefDil != null)
            {
                dilHedef.DilAdi = hedefDil.Ad;
                dilHedef.DilKodu = hedefDil.KisaKod;
            }
            foreach (CipButon cip in hizliDilCipleri)
            {
                cip.Secili = hedefDil != null && ((Dil)cip.Tag).Kod == hedefDil.Kod;
            }
            if (kaynakDil != null && hedefDil != null)
            {
                AyarDeposu.Kaydet("KaynakDil", kaynakDil.Kod);
                AyarDeposu.Kaydet("HedefDil", hedefDil.Kod);
            }
        }

        private void DilDegistiktenSonraCevir()
        {
            if (txtKaynak.Text.Trim().Length > 0 && (chkOtomatik.Checked || txtHedef.TextLength > 0))
            {
                _ = CeviriYapAsync(true);
            }
        }

        private void BtnDegistir_Click(object sender, EventArgs e)
        {
            Dil eskiKaynak = kaynakDil;
            kaynakDil = hedefDil;
            hedefDil = eskiKaynak;
            DilleriGoster();

            if (txtHedef.TextLength > 0)
            {
                ceviriIptali?.Cancel();
                yazmaZamanlayici.Stop();
                string eskiMetin = txtKaynak.Text;
                txtKaynak.Text = txtHedef.Text.Length > EnFazlaKarakter ? txtHedef.Text.Substring(0, EnFazlaKarakter) : txtHedef.Text;
                yazmaZamanlayici.Stop();
                txtHedef.Text = eskiMetin;
                OnerileriGoster(null);
                lblKalite.Text = "";
            }
            DurumYaz("Diller değiştirildi: " + kaynakDil.Ad + " → " + hedefDil.Ad);
        }

        private void TxtKaynak_TextChanged(object sender, EventArgs e)
        {
            KarakterSayaciniGuncelle();
            yazmaZamanlayici.Stop();
            if (txtKaynak.Text.Trim().Length == 0)
            {
                ceviriIptali?.Cancel();
                aktifKayit = null;
                FavoriButonunuGuncelle();
                txtHedef.Clear();
                lblKalite.Text = "";
                ipucu.SetToolTip(lblKalite, null);
                OnerileriGoster(null);
                return;
            }
            if (chkOtomatik.Checked && txtKaynak.Focused)
            {
                yazmaZamanlayici.Start();
            }
        }

        private void TxtKaynak_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                yazmaZamanlayici.Stop();
                _ = CeviriYapAsync(false);
            }
        }

        private void ChkOtomatik_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOtomatik.Checked && txtKaynak.Text.Trim().Length > 0)
            {
                _ = CeviriYapAsync(true);
            }
            DurumYaz(chkOtomatik.Checked ? "Yazarken çeviri açık: yazmayı bıraktığınızda çeviri kendiliğinden yapılır." : "Yazarken çeviri kapalı.");
        }

        private void YazmaZamanlayici_Tick(object sender, EventArgs e)
        {
            yazmaZamanlayici.Stop();
            _ = CeviriYapAsync(true);
        }

        private void BtnCevir_Click(object sender, EventArgs e)
        {
            yazmaZamanlayici.Stop();
            _ = CeviriYapAsync(false);
        }

        private async Task CeviriYapAsync(bool otomatik)
        {
            string metin = txtKaynak.Text.Trim();
            if (metin.Length == 0)
            {
                if (!otomatik)
                {
                    DurumYaz("Önce çevrilecek bir metin yazın.");
                    txtKaynak.Focus();
                }
                return;
            }

            ceviriIptali?.Cancel();
            CancellationTokenSource iptal = new CancellationTokenSource();
            ceviriIptali = iptal;
            Dil kaynak = kaynakDil;
            Dil hedef = hedefDil;

            prgCeviri.Belirsiz = true;
            lblKalite.ForeColor = Tema.MetinSoluk;
            lblKalite.Text = "Çevriliyor...";
            DurumYaz(kaynak.Ad + " → " + hedef.Ad + " çevriliyor...");

            try
            {
                CeviriSonucu sonuc = await ceviriServisi.CevirAsync(metin, kaynak.Kod, hedef.Kod, iptal.Token);
                if (iptal.IsCancellationRequested)
                {
                    return;
                }

                txtHedef.Text = sonuc.Metin;
                ipucu.SetToolTip(lblKalite, null);
                lblKalite.ForeColor = Tema.MetinSoluk;
                lblKalite.Text = sonuc.ParcaSayisi > 1
                    ? sonuc.ParcaSayisi + " parçada çevrildi · eşleşme %" + Math.Round(sonuc.Kalite * 100)
                    : "Eşleşme oranı %" + Math.Round(sonuc.Kalite * 100);
                OnerileriGoster(sonuc.Oneriler);
                aktifKayit = gecmis.Ekle(kaynak.Kod, hedef.Kod, metin, sonuc.Metin);
                FavoriButonunuGuncelle();
                KullanimSayaci.Ekle(metin.Length);
                KullanimiGoster();
                BaglantiDurumunuGoster(true);
                DurumYaz("Çevrildi: " + kaynak.Ad + " → " + hedef.Ad);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
            }
            catch (CeviriHatasi ex)
            {
                HatayiGoster(ex, otomatik);
            }
            finally
            {
                if (ceviriIptali == iptal)
                {
                    ceviriIptali = null;
                    prgCeviri.Belirsiz = false;
                }
                iptal.Dispose();
            }
        }

        private void HatayiGoster(CeviriHatasi hata, bool otomatik)
        {
            txtHedef.Clear();
            lblKalite.ForeColor = Tema.Tehlike;
            lblKalite.Text = "⚠ " + hata.Baslik;
            ipucu.SetToolTip(lblKalite, hata.Message);
            OnerileriGoster(null);
            DurumYaz(hata.Message);

            if (hata.Tur == CeviriHataTuru.BaglantiYok)
            {
                BaglantiDurumunuGoster(false);
            }
            else if (hata.Tur == CeviriHataTuru.SinirAsildi)
            {
                prgKullanim.Renk = Tema.Tehlike;
                prgKullanim.Value = prgKullanim.Maximum;
            }

            if (!otomatik)
            {
                MessageBox.Show(hata.Message, hata.Baslik, MessageBoxButtons.OK,
                    hata.Tur == CeviriHataTuru.Servis || hata.Tur == CeviriHataTuru.GecersizYanit ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
            }
        }

        private void OnerileriGoster(IReadOnlyList<CeviriOnerisi> oneriler)
        {
            flowAlternatifler.SuspendLayout();
            foreach (Control eski in flowAlternatifler.Controls)
            {
                eski.Click -= Oneri_Click;
            }
            while (flowAlternatifler.Controls.Count > 0)
            {
                Control eski = flowAlternatifler.Controls[0];
                flowAlternatifler.Controls.RemoveAt(0);
                eski.Dispose();
            }

            if (oneriler != null)
            {
                foreach (CeviriOnerisi oneri in oneriler)
                {
                    CipButon cip = new CipButon();
                    cip.Text = oneri.Metin.Length > 40 ? oneri.Metin.Substring(0, 40) + "…" : oneri.Metin;
                    cip.EkYazi = "%" + Math.Round(oneri.Kalite * 100);
                    cip.Tag = oneri;
                    cip.Click += Oneri_Click;
                    ipucu.SetToolTip(cip, oneri.Metin);
                    flowAlternatifler.Controls.Add(cip);
                }
            }
            flowAlternatifler.ResumeLayout();

            bool bos = flowAlternatifler.Controls.Count == 0;
            lblAlternatifBos.Visible = bos;
            lblAlternatifBos.Text = oneriler == null
                ? "Çeviri yapınca servisteki benzer çeviriler burada listelenir; birine tıklayınca çeviri o olur."
                : "Bu metin için başka bir çeviri önerisi bulunamadı.";
            if (!bos)
            {
                flowAlternatifler.BringToFront();
            }
        }

        private void Oneri_Click(object sender, EventArgs e)
        {
            CeviriOnerisi oneri = (CeviriOnerisi)((CipButon)sender).Tag;
            txtHedef.Text = oneri.Metin;
            gecmis.CeviriyiGuncelle(aktifKayit, oneri.Metin);
            lblKalite.ForeColor = Tema.MetinSoluk;
            lblKalite.Text = "Seçilen öneri · eşleşme %" + Math.Round(oneri.Kalite * 100);
            DurumYaz("Öneri seçildi.");
        }

        private void BtnFavori_Click(object sender, EventArgs e)
        {
            if (!gecmis.IcindeMi(aktifKayit))
            {
                DurumYaz("Favorilere eklemek için önce bir çeviri yapın.");
                return;
            }
            gecmis.FavoriDegistir(aktifKayit);
            FavoriButonunuGuncelle();
            DurumYaz(aktifKayit.Favori ? "Çeviri favorilere eklendi." : "Çeviri favorilerden çıkarıldı.");
        }

        private void FavoriButonunuGuncelle()
        {
            bool favori = gecmis.IcindeMi(aktifKayit) && aktifKayit.Favori;
            FavoriSimgesiniAyarla(btnFavori, favori);
        }

        private void FavoriSimgesiniAyarla(IkonButon buton, bool favori)
        {
            buton.Ikon = favori ? "\uE735" : "\uE734";
            buton.IkonRengi = favori ? FavoriRengi : Color.Empty;
            ipucu.SetToolTip(buton, favori ? "Favorilerden çıkar" : "Favorilere ekle");
        }

        private void GecmisiListele()
        {
            GecmisKaydi secili = lstGecmis.SelectedItem as GecmisKaydi;
            List<GecmisKaydi> liste = gecmis.Ara(kutuGecmisAra.Metin, chkFavoriler.Checked);

            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();
            foreach (GecmisKaydi kayit in liste)
            {
                lstGecmis.Items.Add(kayit);
            }
            if (secili != null && liste.Contains(secili))
            {
                lstGecmis.SelectedItem = secili;
            }
            lstGecmis.EndUpdate();

            bool filtreVar = kutuGecmisAra.Metin.Trim().Length > 0 || chkFavoriler.Checked;
            lblGecmisSayi.Text = filtreVar ? liste.Count + " / " + gecmis.Sayi + " kayıt" : gecmis.Sayi + " kayıt";
            lblGecmisBos.Visible = liste.Count == 0;
            lblGecmisBos.Text = gecmis.Sayi == 0
                ? "Henüz çeviri yok. Yaptığınız çeviriler burada listelenecek."
                : "Aramaya uyan kayıt bulunamadı.";
            btnDisaAktar.Enabled = liste.Count > 0;
            btnGecmisTemizle.Enabled = gecmis.Sayi > 0;
            DetayGoster(lstGecmis.SelectedItem as GecmisKaydi);
            FavoriButonunuGuncelle();
        }

        private void LstGecmis_SelectedIndexChanged(object sender, EventArgs e)
        {
            DetayGoster(lstGecmis.SelectedItem as GecmisKaydi);
        }

        private void DetayGoster(GecmisKaydi kayit)
        {
            bool var = kayit != null;
            btnDetayAc.Enabled = var;
            btnDetayFavori.Enabled = var;
            btnDetaySil.Enabled = var;
            btnDetayDinle.Enabled = var;
            if (!var)
            {
                lblDetayDiller.Text = "Bir kayıt seçin";
                lblDetayTarih.Text = "";
                txtDetayKaynak.Clear();
                txtDetayHedef.Clear();
                FavoriSimgesiniAyarla(btnDetayFavori, false);
                return;
            }

            Dil kaynak = DilListesi.Bul(kayit.KaynakDil);
            Dil hedef = DilListesi.Bul(kayit.HedefDil);
            lblDetayDiller.Text = (kaynak != null ? kaynak.Ad : kayit.KaynakDil) + " → " + (hedef != null ? hedef.Ad : kayit.HedefDil);
            lblDetayTarih.Text = kayit.Tarih.ToString("dd MMMM yyyy, HH:mm");
            txtDetayKaynak.Text = kayit.KaynakMetin;
            txtDetayHedef.Text = kayit.CeviriMetni;
            FavoriSimgesiniAyarla(btnDetayFavori, kayit.Favori);
        }

        private void LstGecmis_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && lstGecmis.SelectedItem != null)
            {
                BtnDetaySil_Click(sender, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Enter && lstGecmis.SelectedItem != null)
            {
                BtnDetayAc_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnDetayAc_Click(object sender, EventArgs e)
        {
            GecmisKaydi kayit = lstGecmis.SelectedItem as GecmisKaydi;
            if (kayit == null)
            {
                return;
            }

            ceviriIptali?.Cancel();
            yazmaZamanlayici.Stop();
            Dil kaynak = DilListesi.Bul(kayit.KaynakDil);
            Dil hedef = DilListesi.Bul(kayit.HedefDil);
            if (kaynak != null && hedef != null)
            {
                kaynakDil = kaynak;
                hedefDil = hedef;
                DilleriGoster();
            }

            txtKaynak.Text = kayit.KaynakMetin.Length > EnFazlaKarakter ? kayit.KaynakMetin.Substring(0, EnFazlaKarakter) : kayit.KaynakMetin;
            yazmaZamanlayici.Stop();
            txtHedef.Text = kayit.CeviriMetni;
            aktifKayit = kayit;
            FavoriButonunuGuncelle();
            OnerileriGoster(null);
            ipucu.SetToolTip(lblKalite, null);
            lblKalite.ForeColor = Tema.MetinSoluk;
            lblKalite.Text = "Geçmişten açıldı · " + kayit.Tarih.ToString("dd.MM.yyyy HH:mm");
            SayfaGoster(navCeviri);
            DurumYaz("Geçmişteki çeviri açıldı.");
        }

        private void BtnDetayFavori_Click(object sender, EventArgs e)
        {
            GecmisKaydi kayit = lstGecmis.SelectedItem as GecmisKaydi;
            if (kayit != null)
            {
                gecmis.FavoriDegistir(kayit);
                DurumYaz(kayit.Favori ? "Favorilere eklendi." : "Favorilerden çıkarıldı.");
            }
        }

        private void BtnDetaySil_Click(object sender, EventArgs e)
        {
            GecmisKaydi kayit = lstGecmis.SelectedItem as GecmisKaydi;
            if (kayit == null)
            {
                return;
            }

            int sira = lstGecmis.SelectedIndex;
            gecmis.Sil(kayit);
            if (lstGecmis.Items.Count > 0)
            {
                lstGecmis.SelectedIndex = Math.Min(sira, lstGecmis.Items.Count - 1);
            }
            DurumYaz("Kayıt silindi.");
        }

        private void BtnGecmisTemizle_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Favoriler dahil " + gecmis.Sayi + " kaydın hepsi silinsin mi? Bu işlem geri alınamaz.",
                "Geçmişi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap == DialogResult.Yes)
            {
                gecmis.Temizle();
                aktifKayit = null;
                FavoriButonunuGuncelle();
                DurumYaz("Geçmiş temizlendi.");
            }
        }

        private void BtnDisaAktar_Click(object sender, EventArgs e)
        {
            List<GecmisKaydi> liste = lstGecmis.Items.Cast<GecmisKaydi>().ToList();
            if (liste.Count == 0)
            {
                return;
            }

            dlgKaydet.Title = "Geçmişi kaydet";
            dlgKaydet.Filter = "Metin dosyası (*.txt)|*.txt|CSV dosyası, Excel (*.csv)|*.csv|JSON dosyası (*.json)|*.json";
            dlgKaydet.FilterIndex = 1;
            dlgKaydet.FileName = "ceviri_gecmisi_" + DateTime.Now.ToString("yyyy-MM-dd");
            dlgKaydet.OverwritePrompt = true;
            string sonKlasor = AyarDeposu.Oku("KayitKlasoru");
            if (!string.IsNullOrEmpty(sonKlasor) && System.IO.Directory.Exists(sonKlasor))
            {
                dlgKaydet.InitialDirectory = sonKlasor;
            }
            if (dlgKaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            DisaAktarmaBicimi bicim = dlgKaydet.FilterIndex == 2 ? DisaAktarmaBicimi.Csv
                : dlgKaydet.FilterIndex == 3 ? DisaAktarmaBicimi.Json : DisaAktarmaBicimi.Metin;
            try
            {
                GecmisDisaAktarici.Kaydet(dlgKaydet.FileName, liste, bicim);
                AyarDeposu.Kaydet("KayitKlasoru", System.IO.Path.GetDirectoryName(dlgKaydet.FileName));
                DurumYaz(liste.Count + " kayıt kaydedildi.");
                DialogResult ac = MessageBox.Show(liste.Count + " kayıt kaydedildi:\n" + dlgKaydet.FileName + "\n\nDosya şimdi açılsın mı?",
                    "Kaydedildi", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (ac == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlgKaydet.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException || ex is System.ComponentModel.Win32Exception)
            {
                MessageBox.Show("Dosya kaydedilemedi ya da açılamadı:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Ag_DurumDegisti(object sender, NetworkAvailabilityEventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke((Action)(() => BaglantiDurumunuGoster(e.IsAvailable)));
            }
        }

        private void BaglantiDurumunuGoster(bool baglantiVar)
        {
            lblBaglanti.Text = baglantiVar ? "● Çevrimiçi" : "● Çevrimdışı";
            lblBaglanti.ForeColor = baglantiVar ? Tema.Basari : Tema.Tehlike;
            ipucu.SetToolTip(lblBaglanti, baglantiVar
                ? "İnternet bağlantısı var, çeviri servisi kullanılabilir."
                : "İnternet bağlantısı yok. Çeviri ve sözlük için bağlantı gerekir.");
        }

        private void KullanimiGoster()
        {
            int kullanilan = KullanimSayaci.Bugun;
            lblKullanim.Text = "Bugün " + kullanilan.ToString("N0") + " / " + KullanimSayaci.GunlukSinir.ToString("N0") + " karakter";
            prgKullanim.Value = Math.Min(kullanilan, KullanimSayaci.GunlukSinir);
            prgKullanim.Renk = kullanilan >= KullanimSayaci.GunlukSinir * 0.9 ? Tema.Uyari : Tema.Vurgu;
        }

        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            NetworkChange.NetworkAvailabilityChanged -= Ag_DurumDegisti;
            ceviriIptali?.Cancel();
            sozlukIptali?.Cancel();
            okuyucu.Dispose();
        }

        private void SesliOku(Control buton, string metin, Dil dil)
        {
            if (okuyucu.Okuyor && okuyucu.Sahip == buton)
            {
                okuyucu.Durdur();
                return;
            }
            if (string.IsNullOrWhiteSpace(metin) || dil == null)
            {
                DurumYaz("Sesli okunacak bir metin yok.");
                return;
            }

            try
            {
                okuyucu.Oku(metin, dil, buton);
                OkumaButonlariniGuncelle();
                DurumYaz(dil.Ad + " metin sesli okunuyor...");
            }
            catch (InvalidOperationException ex)
            {
                DurumYaz("Sesli okuma yapılamadı.");
                MessageBox.Show(ex.Message, "Sesli Okuma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDetayDinle_Click(object sender, EventArgs e)
        {
            GecmisKaydi kayit = lstGecmis.SelectedItem as GecmisKaydi;
            if (kayit != null)
            {
                SesliOku(btnDetayDinle, kayit.CeviriMetni, DilListesi.Bul(kayit.HedefDil));
            }
        }

        private void Okuyucu_OkumaBitti(object sender, EventArgs e)
        {
            if (IsDisposed)
            {
                return;
            }
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => Okuyucu_OkumaBitti(sender, e)));
                return;
            }
            OkumaButonlariniGuncelle();
            DurumYaz("Sesli okuma bitti.");
        }

        private void OkumaButonlariniGuncelle()
        {
            foreach (IkonButon buton in new[] { btnKaynakDinle, btnHedefDinle, btnDetayDinle })
            {
                bool okuyor = okuyucu.Okuyor && okuyucu.Sahip == buton;
                buton.Ikon = okuyor ? "\uE71A" : "\uE767";
                buton.IkonRengi = okuyor ? Tema.Vurgu : Color.Empty;
                ipucu.SetToolTip(buton, okuyor ? "Okumayı durdur" : buton == btnKaynakDinle ? "Metni sesli oku" : "Çeviriyi sesli oku");
            }
            bool kelimeOkunuyor = okuyucu.Okuyor && okuyucu.Sahip == btnKelimeDinle;
            btnKelimeDinle.Text = kelimeOkunuyor ? "Durdur" : "Dinle";
            btnKelimeDinle.Ikon = kelimeOkunuyor ? "\uE71A" : "\uE767";
        }

        private void SozlukDilleriniDoldur()
        {
            cmbSozlukDil.Items.Clear();
            foreach (Dil dil in DilListesi.Tumu)
            {
                if (dil.Kod != "en")
                {
                    cmbSozlukDil.Items.Add(dil);
                }
            }
            Dil kayitli = DilListesi.Bul(AyarDeposu.Oku("SozlukDili") ?? "tr");
            cmbSozlukDil.SelectedItem = kayitli != null && kayitli.Kod != "en" ? kayitli : DilListesi.Bul("tr");
        }

        private async Task SozlukteAraAsync(string kelime)
        {
            kelime = (kelime ?? "").Trim();
            if (kelime.Length == 0)
            {
                DurumYaz("Aramak için bir kelime yazın.");
                kutuKelime.Odaklan();
                return;
            }
            if (!SozlukServisi.KelimeGecerliMi(kelime))
            {
                MessageBox.Show("Sözlükte aramak için İngilizce harflerden oluşan tek bir kelime yazın (en fazla 40 harf).\n\nÖrnek: light, apple, run",
                    "Geçersiz Kelime", MessageBoxButtons.OK, MessageBoxIcon.Information);
                kutuKelime.Odaklan();
                return;
            }

            sozlukIptali?.Cancel();
            CancellationTokenSource iptal = new CancellationTokenSource();
            sozlukIptali = iptal;
            btnAra.Enabled = false;
            AnlamlariTemizle();
            lblAnlamBos.Text = "\"" + kelime + "\" aranıyor...";
            lblAnlamBos.Visible = true;
            DurumYaz("Sözlükte aranıyor: " + kelime);

            try
            {
                SozlukSonucu sonuc = await sozlukServisi.AraAsync(kelime, iptal.Token);
                if (iptal.IsCancellationRequested)
                {
                    return;
                }
                SozlukSonucunuGoster(sonuc);
                await KelimeCevirisiniGosterAsync(sonuc.Kelime, iptal.Token);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
            }
            catch (CeviriHatasi ex)
            {
                KelimeKartiniSifirla();
                lblAnlamBos.Text = "⚠ " + ex.Message;
                lblAnlamBos.Visible = true;
                DurumYaz(ex.Message);
                if (ex.Tur == CeviriHataTuru.BaglantiYok)
                {
                    BaglantiDurumunuGoster(false);
                }
                MessageBox.Show(ex.Message, ex.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (sozlukIptali == iptal)
                {
                    sozlukIptali = null;
                    btnAra.Enabled = true;
                }
                iptal.Dispose();
            }
        }

        private void SozlukSonucunuGoster(SozlukSonucu sonuc)
        {
            sonSozlukSonucu = sonuc;
            lblKelime.Text = sonuc.Kelime;
            lblOkunus.Text = sonuc.Okunus.Length > 0 ? sonuc.Okunus : "Okunuş bilgisi yok";
            btnKelimeDinle.Enabled = true;
            EsAnlamlilariGoster(sonuc.EsAnlamlilar);

            if (!sonuc.Bulundu)
            {
                lblAnlamBos.Text = "\"" + sonuc.Kelime + "\" için sözlükte bir anlam bulunamadı. Yazımını kontrol edin ya da başka bir kelime deneyin.";
                lblAnlamBos.Visible = true;
                DurumYaz("Kelime sözlükte bulunamadı.");
                return;
            }

            lblAnlamBos.Visible = false;
            int genislik = flowAnlamlar.ClientSize.Width - Tema.Olcekle(flowAnlamlar, 28);
            flowAnlamlar.SuspendLayout();
            foreach (KelimeAnlami anlam in sonuc.Anlamlar)
            {
                Label tur = new Label();
                tur.AutoSize = true;
                tur.Font = new Font("Segoe UI Semibold", 10.5f);
                tur.ForeColor = Tema.Vurgu;
                tur.Margin = new Padding(0, flowAnlamlar.Controls.Count == 0 ? 0 : 12, 0, 4);
                tur.Text = anlam.TurkceTur + "  ·  " + anlam.Tur;
                flowAnlamlar.Controls.Add(tur);

                int sira = 1;
                foreach (KelimeTanimi tanim in anlam.Tanimlar)
                {
                    Label metin = new Label();
                    metin.AutoSize = true;
                    metin.MaximumSize = new Size(genislik, 0);
                    metin.Font = new Font("Segoe UI", 10f);
                    metin.ForeColor = Tema.MetinBirincil;
                    metin.Margin = new Padding(Tema.Olcekle(flowAnlamlar, 8), 2, 0, 2);
                    metin.Text = sira + ". " + tanim.Metin;
                    flowAnlamlar.Controls.Add(metin);

                    if (tanim.Ornek.Length > 0)
                    {
                        Label ornek = new Label();
                        ornek.AutoSize = true;
                        ornek.MaximumSize = new Size(genislik - Tema.Olcekle(flowAnlamlar, 18), 0);
                        ornek.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
                        ornek.ForeColor = Tema.MetinSoluk;
                        ornek.Margin = new Padding(Tema.Olcekle(flowAnlamlar, 26), 0, 0, 4);
                        ornek.Text = "“" + tanim.Ornek + "”";
                        flowAnlamlar.Controls.Add(ornek);
                    }
                    sira++;
                }
            }
            flowAnlamlar.ResumeLayout();
            flowAnlamlar.BringToFront();
            DurumYaz("\"" + sonuc.Kelime + "\" için " + sonuc.Anlamlar.Sum(a => a.Tanimlar.Count) + " anlam bulundu.");
        }

        private void KelimeKartiniSifirla()
        {
            sonSozlukSonucu = null;
            lblKelime.Text = "Kelime";
            lblOkunus.Text = "Okunuşu burada görünür";
            lblTurkcesi.ForeColor = Tema.Vurgu;
            lblTurkcesi.Text = "-";
            ipucu.SetToolTip(lblTurkcesi, null);
            btnKelimeDinle.Enabled = false;
            EsAnlamlilariGoster(null);
        }

        private void AnlamlariTemizle()
        {
            while (flowAnlamlar.Controls.Count > 0)
            {
                Control eski = flowAnlamlar.Controls[0];
                flowAnlamlar.Controls.RemoveAt(0);
                eski.Dispose();
            }
        }

        private void EsAnlamlilariGoster(List<string> esAnlamlilar)
        {
            while (flowEsAnlamlar.Controls.Count > 0)
            {
                Control eski = flowEsAnlamlar.Controls[0];
                flowEsAnlamlar.Controls.RemoveAt(0);
                eski.Click -= EsAnlamli_Click;
                eski.Dispose();
            }

            if (esAnlamlilar == null)
            {
                return;
            }
            if (esAnlamlilar.Count == 0)
            {
                Label yok = new Label();
                yok.AutoSize = true;
                yok.Font = new Font("Segoe UI", 9f);
                yok.ForeColor = Tema.MetinSoluk;
                yok.Text = "Eş anlamlı bulunamadı.";
                flowEsAnlamlar.Controls.Add(yok);
                return;
            }

            foreach (string kelime in esAnlamlilar)
            {
                CipButon cip = new CipButon();
                cip.Text = kelime;
                cip.Click += EsAnlamli_Click;
                ipucu.SetToolTip(cip, "\"" + kelime + "\" kelimesini ara");
                flowEsAnlamlar.Controls.Add(cip);
            }
        }

        private void EsAnlamli_Click(object sender, EventArgs e)
        {
            string kelime = ((CipButon)sender).Text;
            kutuKelime.Metin = kelime;
            _ = SozlukteAraAsync(kelime);
        }

        private async Task KelimeCevirisiniGosterAsync(string kelime, CancellationToken iptal)
        {
            Dil hedef = cmbSozlukDil.SelectedItem as Dil;
            if (hedef == null || string.IsNullOrWhiteSpace(kelime))
            {
                return;
            }

            lblTurkcesi.ForeColor = Tema.MetinSoluk;
            lblTurkcesi.Text = "çevriliyor...";
            try
            {
                CeviriSonucu sonuc = await ceviriServisi.CevirAsync(kelime, "en", hedef.Kod, iptal);
                if (iptal.IsCancellationRequested)
                {
                    return;
                }
                lblTurkcesi.ForeColor = Tema.Vurgu;
                lblTurkcesi.Text = sonuc.Metin;
                ipucu.SetToolTip(lblTurkcesi, sonuc.Metin);
                KullanimSayaci.Ekle(kelime.Length);
                KullanimiGoster();
            }
            catch (CeviriHatasi ex)
            {
                lblTurkcesi.ForeColor = Tema.Tehlike;
                lblTurkcesi.Text = "çevrilemedi";
                ipucu.SetToolTip(lblTurkcesi, ex.Message);
            }
        }

        private void CmbSozlukDil_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dil dil = cmbSozlukDil.SelectedItem as Dil;
            if (dil == null)
            {
                return;
            }
            AyarDeposu.Kaydet("SozlukDili", dil.Kod);
            if (sonSozlukSonucu != null && sozlukIptali == null)
            {
                _ = KelimeCevirisiniGosterAsync(sonSozlukSonucu.Kelime, CancellationToken.None);
            }
        }

        private void KarakterSayaciniGuncelle()
        {
            int uzunluk = txtKaynak.TextLength;
            halkaKarakter.Deger = uzunluk;
            lblKarakter.Text = uzunluk + " / " + EnFazlaKarakter;
            lblKarakter.ForeColor = uzunluk >= EnFazlaKarakter * 0.8 ? halkaKarakter.DurumRengi : Tema.MetinSoluk;
        }

        private void BtnYapistir_Click(object sender, EventArgs e)
        {
            if (!Clipboard.ContainsText())
            {
                DurumYaz("Panoda yapıştırılacak metin yok.");
                return;
            }

            string metin = Clipboard.GetText();
            if (metin.Length > EnFazlaKarakter)
            {
                metin = metin.Substring(0, EnFazlaKarakter);
                DurumYaz("Metin " + EnFazlaKarakter + " karakterden uzun olduğu için kısaltıldı.");
            }
            txtKaynak.Text = metin;
            txtKaynak.SelectionStart = txtKaynak.TextLength;
            txtKaynak.Focus();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            ceviriIptali?.Cancel();
            yazmaZamanlayici.Stop();
            txtKaynak.Clear();
            txtHedef.Clear();
            lblKalite.Text = "";
            OnerileriGoster(null);
            txtKaynak.Focus();
        }

        private void BtnKopyala_Click(object sender, EventArgs e)
        {
            if (txtHedef.TextLength == 0)
            {
                DurumYaz("Kopyalanacak bir çeviri yok.");
                return;
            }
            Clipboard.SetText(txtHedef.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }
    }
}
