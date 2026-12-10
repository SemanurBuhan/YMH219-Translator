using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class KartPanel : Panel
    {
        private string baslik = "";
        private Color kenarRengi = Tema.KartKenar;

        public KartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Tema.Kart;
        }

        [DefaultValue("")]
        public string Baslik
        {
            get { return baslik; }
            set
            {
                baslik = value ?? "";
                Invalidate();
            }
        }

        public Color KenarRengi
        {
            get { return kenarRengi; }
            set
            {
                kenarRengi = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeKenarRengi()
        {
            return kenarRengi != Tema.KartKenar;
        }

        private void ResetKenarRengi()
        {
            KenarRengi = Tema.KartKenar;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color arka = Parent != null ? Parent.BackColor : Tema.Icerik;
            e.Graphics.Clear(arka);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 8)))
            using (SolidBrush dolgu = new SolidBrush(BackColor))
            using (Pen kenar = new Pen(kenarRengi))
            {
                e.Graphics.FillPath(dolgu, yol);
                e.Graphics.DrawPath(kenar, yol);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (baslik.Length == 0)
            {
                return;
            }

            using (Font yazi = new Font("Segoe UI Semibold", 11f))
            {
                TextRenderer.DrawText(e.Graphics, baslik, yazi, new Point(Tema.Olcekle(this, 16), Tema.Olcekle(this, 12)), Tema.MetinBirincil);
            }
        }
    }
}
