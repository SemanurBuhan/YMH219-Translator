using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public enum IkonButonStili
    {
        Sade,
        Kenarli,
        Vurgulu
    }

    public class IkonButon : Control
    {
        private string ikon = "";
        private IkonButonStili stil = IkonButonStili.Sade;
        private bool yuvarlak;
        private float ikonBoyutu = 12f;
        private Color ikonRengi = Color.Empty;
        private bool uzerinde;
        private bool basili;

        public IkonButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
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

        [DefaultValue(IkonButonStili.Sade)]
        public IkonButonStili Stil
        {
            get { return stil; }
            set
            {
                stil = value;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool Yuvarlak
        {
            get { return yuvarlak; }
            set
            {
                yuvarlak = value;
                Invalidate();
            }
        }

        [DefaultValue(12f)]
        public float IkonBoyutu
        {
            get { return ikonBoyutu; }
            set
            {
                ikonBoyutu = value;
                Invalidate();
            }
        }

        public Color IkonRengi
        {
            get { return ikonRengi; }
            set
            {
                ikonRengi = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeIkonRengi()
        {
            return !ikonRengi.IsEmpty;
        }

        private void ResetIkonRengi()
        {
            IkonRengi = Color.Empty;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            uzerinde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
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

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        private GraphicsPath Sekil(RectangleF alan)
        {
            if (yuvarlak)
            {
                GraphicsPath yol = new GraphicsPath();
                yol.AddEllipse(alan);
                return yol;
            }
            return Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 6));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color yazi = !ikonRengi.IsEmpty ? ikonRengi : Tema.MetinBirincil;
            Color dolgu = Color.Empty;
            Color kenar = Color.Empty;

            if (stil == IkonButonStili.Vurgulu)
            {
                dolgu = basili ? ControlPaint.Dark(Tema.Vurgu, 0.1f) : uzerinde ? ControlPaint.Light(Tema.Vurgu, 0.15f) : Tema.Vurgu;
                yazi = Color.White;
            }
            else if (stil == IkonButonStili.Kenarli)
            {
                dolgu = basili ? Color.FromArgb(238, 238, 238) : uzerinde ? Tema.VurguAcik : Color.White;
                kenar = Color.FromArgb(218, 218, 218);
                if (ikonRengi.IsEmpty)
                {
                    yazi = Tema.Vurgu;
                }
            }
            else if (uzerinde || basili)
            {
                dolgu = Color.FromArgb(basili ? 26 : 14, 0, 0, 0);
            }

            if (!Enabled)
            {
                yazi = Color.FromArgb(180, 180, 180);
                if (stil == IkonButonStili.Vurgulu)
                {
                    dolgu = Color.FromArgb(205, 205, 205);
                    yazi = Color.White;
                }
            }

            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Sekil(alan))
            {
                if (!dolgu.IsEmpty)
                {
                    using (SolidBrush firca = new SolidBrush(dolgu))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                if (!kenar.IsEmpty)
                {
                    using (Pen kalem = new Pen(kenar))
                    {
                        g.DrawPath(kalem, yol);
                    }
                }
            }

            if (Focused && ShowFocusCues)
            {
                RectangleF odak = new RectangleF(2.5f, 2.5f, Width - 5.5f, Height - 5.5f);
                using (GraphicsPath yol = Sekil(odak))
                using (Pen kalem = new Pen(stil == IkonButonStili.Vurgulu ? Color.White : Tema.MetinBirincil, 1.5f))
                {
                    g.DrawPath(kalem, yol);
                }
            }

            TextRenderer.DrawText(g, ikon, Tema.IkonFontu(ikonBoyutu), ClientRectangle, yazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
