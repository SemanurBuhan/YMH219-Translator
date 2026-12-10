using System;
using System.Collections.Generic;
using System.Drawing;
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

            lblAlternatifBos.BringToFront();
            lblAnlamBos.BringToFront();
            lblGecmisBos.BringToFront();

            HizliDilleriOlustur();
            IpuclariniAyarla();
            KaynakDiliSec(DilListesi.Bul("en"));
            HedefDiliSec(DilListesi.Bul("tr"));
            KarakterSayaciniGuncelle();
        }

        private void IpuclariniAyarla()
        {
            ipucu.SetToolTip(btnYapistir, "Panodan yapıştır");
            ipucu.SetToolTip(btnKaynakDinle, "Metni sesli oku");
            ipucu.SetToolTip(btnTemizle, "Metni temizle");
            ipucu.SetToolTip(btnDegistir, "Dilleri değiştir");
            ipucu.SetToolTip(btnKopyala, "Çeviriyi kopyala");
            ipucu.SetToolTip(btnHedefDinle, "Çeviriyi sesli oku");
            ipucu.SetToolTip(btnFavori, "Favorilere ekle");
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
        }

        private void HizliDil_Click(object sender, EventArgs e)
        {
            HedefDiliSec((Dil)((CipButon)sender).Tag);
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
        }

        private void BtnDegistir_Click(object sender, EventArgs e)
        {
            Dil eskiKaynak = kaynakDil;
            kaynakDil = hedefDil;
            hedefDil = eskiKaynak;
            DilleriGoster();

            if (txtHedef.TextLength > 0)
            {
                string eskiMetin = txtKaynak.Text;
                txtKaynak.Text = txtHedef.Text;
                txtHedef.Text = eskiMetin;
            }
            DurumYaz("Diller değiştirildi: " + kaynakDil.Ad + " → " + hedefDil.Ad);
        }

        private void TxtKaynak_TextChanged(object sender, EventArgs e)
        {
            KarakterSayaciniGuncelle();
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
            txtKaynak.Clear();
            txtHedef.Clear();
            lblKalite.Text = "";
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
