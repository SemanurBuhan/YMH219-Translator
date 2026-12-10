using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class KarakterHalkasi : Control
    {
        private int deger;
        private int enFazla = 500;

        public KarakterHalkasi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [DefaultValue(0)]
        public int Deger
        {
            get { return deger; }
            set
            {
                deger = Math.Max(0, value);
                Invalidate();
            }
        }

        [DefaultValue(500)]
        public int EnFazla
        {
            get { return enFazla; }
            set
            {
                enFazla = Math.Max(1, value);
                Invalidate();
            }
        }

        public Color DurumRengi
        {
            get
            {
                float oran = deger / (float)enFazla;
                return oran >= 1f ? Tema.Tehlike : oran >= 0.8f ? Tema.Uyari : Tema.Vurgu;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float kalinlik = Tema.Olcekle(this, 3);
            float cap = Math.Min(Width, Height) - kalinlik - 2;
            RectangleF halka = new RectangleF((Width - cap) / 2f, (Height - cap) / 2f, cap, cap);
            using (Pen ray = new Pen(Color.FromArgb(232, 232, 232), kalinlik))
            {
                g.DrawEllipse(ray, halka);
            }

            float oran = Math.Min(1f, deger / (float)enFazla);
            if (oran > 0)
            {
                using (Pen dolu = new Pen(DurumRengi, kalinlik))
                {
                    dolu.StartCap = LineCap.Round;
                    dolu.EndCap = LineCap.Round;
                    g.DrawArc(dolu, halka, -90, Math.Max(1f, 360f * oran));
                }
            }

            if (oran >= 0.8f)
            {
                using (Font yazi = new Font("Segoe UI Semibold", 7f))
                {
                    TextRenderer.DrawText(g, (enFazla - deger).ToString(), yazi, ClientRectangle, DurumRengi,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }
    }
}
