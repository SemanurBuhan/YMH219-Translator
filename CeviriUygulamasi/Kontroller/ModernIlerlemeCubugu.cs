using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class ModernIlerlemeCubugu : Control
    {
        private readonly Timer animasyon = new Timer();
        private int deger;
        private int enFazla = 100;
        private bool belirsiz;
        private float kayma;

        public ModernIlerlemeCubugu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Renk = Tema.Vurgu;
            animasyon.Interval = 25;
            animasyon.Tick += Animasyon_Tick;
        }

        [DefaultValue(0)]
        public int Value
        {
            get { return deger; }
            set
            {
                deger = Math.Max(0, Math.Min(enFazla, value));
                Invalidate();
            }
        }

        [DefaultValue(100)]
        public int Maximum
        {
            get { return enFazla; }
            set
            {
                enFazla = Math.Max(1, value);
                deger = Math.Min(deger, enFazla);
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool Belirsiz
        {
            get { return belirsiz; }
            set
            {
                belirsiz = value;
                kayma = 0;
                animasyon.Enabled = value;
                Invalidate();
            }
        }

        public Color Renk { get; set; }

        private void Animasyon_Tick(object sender, EventArgs e)
        {
            kayma += Width / 60f;
            if (kayma > Width * 1.4f)
            {
                kayma = 0;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float yaricap = Height / 2f;
            RectangleF ray = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(ray, yaricap))
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(225, 225, 225)))
            {
                g.FillPath(firca, yol);
            }

            RectangleF dolu;
            if (belirsiz)
            {
                float genislik = Width * 0.3f;
                dolu = new RectangleF(kayma - genislik, 0, genislik, Height - 1);
                g.SetClip(ray);
            }
            else
            {
                dolu = new RectangleF(0, 0, (Width - 1) * deger / (float)enFazla, Height - 1);
            }

            if (dolu.Width > 0.5f)
            {
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(dolu, yaricap))
                using (SolidBrush firca = new SolidBrush(Renk))
                {
                    g.FillPath(firca, yol);
                }
            }
            g.ResetClip();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animasyon.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
