using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;
using CeviriUygulamasi.Modeller;
using CeviriUygulamasi.Servisler;

namespace CeviriUygulamasi.Kontroller
{
    public class GecmisListesi : ListBox
    {
        private static readonly Color FavoriRengi = Color.FromArgb(234, 163, 0);

        public GecmisListesi()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            BorderStyle = BorderStyle.None;
            IntegralHeight = false;
            BackColor = Tema.Kart;
            ItemHeight = 74;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ItemHeight = Tema.Olcekle(this, 74);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush arka = new SolidBrush(BackColor))
            {
                g.FillRectangle(arka, e.Bounds);
            }
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                return;
            }

            GecmisKaydi kayit = Items[e.Index] as GecmisKaydi;
            if (kayit == null)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Rectangle kutu = Rectangle.Inflate(e.Bounds, -Tema.Olcekle(this, 4), -Tema.Olcekle(this, 3));
            if (secili)
            {
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(kutu, Tema.Olcekle(this, 6)))
                using (SolidBrush firca = new SolidBrush(Tema.VurguAcik))
                {
                    g.FillPath(firca, yol);
                }
                int cubukYuksekligi = Tema.Olcekle(this, 18);
                Rectangle cubuk = new Rectangle(kutu.X, kutu.Y + (kutu.Height - cubukYuksekligi) / 2, Tema.Olcekle(this, 3), cubukYuksekligi);
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(cubuk, cubuk.Width / 2f))
                using (SolidBrush firca = new SolidBrush(Tema.Vurgu))
                {
                    g.FillPath(firca, yol);
                }
            }
            else
            {
                using (Pen ayirici = new Pen(Color.FromArgb(238, 238, 238)))
                {
                    g.DrawLine(ayirici, kutu.Left + Tema.Olcekle(this, 12), e.Bounds.Bottom - 1, kutu.Right - Tema.Olcekle(this, 12), e.Bounds.Bottom - 1);
                }
            }

            int x = kutu.X + Tema.Olcekle(this, 14);
            int genislik = kutu.Width - Tema.Olcekle(this, 28);
            int satir = kutu.Height / 3;

            Dil kaynak = DilListesi.Bul(kayit.KaynakDil);
            Dil hedef = DilListesi.Bul(kayit.HedefDil);
            string diller = (kaynak != null ? kaynak.KisaKod : kayit.KaynakDil) + "  →  " + (hedef != null ? hedef.KisaKod : kayit.HedefDil);
            using (Font kucuk = new Font("Segoe UI Semibold", 8f))
            {
                TextRenderer.DrawText(g, diller, kucuk, new Rectangle(x, kutu.Y + Tema.Olcekle(this, 4), genislik, satir),
                    Tema.Vurgu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            using (Font tarihYazisi = new Font("Segoe UI", 8f))
            {
                TextRenderer.DrawText(g, kayit.Tarih.ToString("dd.MM.yyyy HH:mm"), tarihYazisi,
                    new Rectangle(x, kutu.Y + Tema.Olcekle(this, 4), genislik, satir), Tema.MetinSoluk,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            int yildizGenisligi = kayit.Favori ? Tema.Olcekle(this, 22) : 0;
            using (Font kalin = new Font("Segoe UI Semibold", 10f))
            {
                TextRenderer.DrawText(g, TekSatir(kayit.KaynakMetin), kalin,
                    new Rectangle(x, kutu.Y + satir, genislik - yildizGenisligi, satir + Tema.Olcekle(this, 2)),
                    Tema.MetinBirincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
            if (kayit.Favori)
            {
                TextRenderer.DrawText(g, "", Tema.IkonFontu(10f),
                    new Rectangle(x + genislik - yildizGenisligi, kutu.Y + satir, yildizGenisligi, satir), FavoriRengi,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
            using (Font normal = new Font("Segoe UI", 9.5f))
            {
                TextRenderer.DrawText(g, TekSatir(kayit.CeviriMetni), normal,
                    new Rectangle(x, kutu.Y + satir * 2 - Tema.Olcekle(this, 2), genislik, satir),
                    Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
        }

        private static string TekSatir(string metin)
        {
            return (metin ?? "").Replace("\r", " ").Replace("\n", " ");
        }
    }
}
