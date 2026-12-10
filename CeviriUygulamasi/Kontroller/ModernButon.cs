using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public enum ButonStili
    {
        Vurgulu,
        Ikincil,
        Basari,
        Tehlike
    }

    public class ModernButon : Button
    {
        private ButonStili stil = ButonStili.Ikincil;
        private string ikon = "";
        private bool uzerinde;
        private bool basili;

        public ModernButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        [DefaultValue(ButonStili.Ikincil)]
        public ButonStili Stil
        {
            get { return stil; }
            set
            {
                stil = value;
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string Ikon
        {
            get { return ikon; }
            set
            {
                ikon = value ?? "";
                Invalidate();
            }
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            base.OnMouseEnter(e);
            uzerinde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            uzerinde = false;
            basili = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            basili = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            basili = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(System.EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        private void RenkleriBul(out Color dolgu, out Color yazi, out Color kenar)
        {
            if (stil == ButonStili.Ikincil)
            {
                dolgu = basili ? Color.FromArgb(240, 240, 240) : uzerinde ? Color.FromArgb(246, 246, 246) : Color.FromArgb(251, 251, 251);
                yazi = Enabled ? Tema.MetinBirincil : Color.FromArgb(170, 170, 170);
                kenar = Color.FromArgb(222, 222, 222);
                return;
            }

            Color ana = stil == ButonStili.Basari ? Tema.Basari : stil == ButonStili.Tehlike ? Tema.Tehlike : Tema.Vurgu;
            if (!Enabled)
            {
                dolgu = Color.FromArgb(200, 200, 200);
                yazi = Color.White;
            }
            else if (basili)
            {
                dolgu = ControlPaint.Dark(ana, 0.1f);
                yazi = Color.FromArgb(235, 235, 235);
            }
            else if (uzerinde)
            {
                dolgu = ControlPaint.Light(ana, 0.15f);
                yazi = Color.White;
            }
            else
            {
                dolgu = ana;
                yazi = Color.White;
            }
            kenar = dolgu;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color dolgu, yazi, kenar;
            RenkleriBul(out dolgu, out yazi, out kenar);

            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 5)))
            using (SolidBrush firca = new SolidBrush(dolgu))
            using (Pen kalem = new Pen(kenar))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            if (Focused && ShowFocusCues)
            {
                RectangleF odak = new RectangleF(2.5f, 2.5f, Width - 5.5f, Height - 5.5f);
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(odak, Tema.Olcekle(this, 4)))
                using (Pen kalem = new Pen(stil == ButonStili.Ikincil ? Tema.MetinBirincil : Color.White, 1.5f))
                {
                    g.DrawPath(kalem, yol);
                }
            }

            Size yaziBoyutu = TextRenderer.MeasureText(g, Text, Font);
            int ikonGenislik = 0;
            Font ikonFontu = Tema.IkonFontu(Font.Size);
            if (ikon.Length > 0)
            {
                ikonGenislik = TextRenderer.MeasureText(g, ikon, ikonFontu, Size.Empty, TextFormatFlags.NoPadding).Width + Tema.Olcekle(this, 8);
            }

            int x = (Width - yaziBoyutu.Width - ikonGenislik) / 2;
            if (ikon.Length > 0)
            {
                Rectangle ikonAlani = new Rectangle(x, 0, ikonGenislik, Height);
                TextRenderer.DrawText(g, ikon, ikonFontu, ikonAlani, yazi, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }

            Rectangle yaziAlani = new Rectangle(x + ikonGenislik, 0, yaziBoyutu.Width, Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, yazi, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
    }
}
