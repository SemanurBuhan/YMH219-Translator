using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class CipButon : Control
    {
        private bool secili;
        private string ekYazi = "";
        private bool uzerinde;

        public CipButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
            Font = new Font("Segoe UI", 9f);
            Margin = new Padding(0, 0, 6, 6);
        }

        [DefaultValue(false)]
        public bool Secili
        {
            get { return secili; }
            set
            {
                secili = value;
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string EkYazi
        {
            get { return ekYazi; }
            set
            {
                ekYazi = value ?? "";
                BoyutuAyarla();
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            BoyutuAyarla();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            BoyutuAyarla();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int yatay = Tema.Olcekle(this, 14);
            int genislik = TextRenderer.MeasureText(Text, Font).Width + yatay * 2;
            if (ekYazi.Length > 0)
            {
                genislik += TextRenderer.MeasureText(ekYazi, Font).Width + Tema.Olcekle(this, 4);
            }
            return new Size(genislik, Tema.Olcekle(this, 30));
        }

        private void BoyutuAyarla()
        {
            Size = GetPreferredSize(Size.Empty);
            Invalidate();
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color dolgu = secili ? Tema.VurguAcik : uzerinde ? Color.FromArgb(244, 244, 244) : Color.White;
            Color kenar = secili ? Tema.Vurgu : Focused && ShowFocusCues ? Tema.MetinIkincil : Color.FromArgb(222, 222, 222);
            Color yazi = secili ? Tema.Vurgu : Tema.MetinBirincil;

            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, alan.Height / 2f))
            using (SolidBrush firca = new SolidBrush(dolgu))
            using (Pen kalem = new Pen(kenar))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            int x = Tema.Olcekle(this, 14);
            Size yaziBoyutu = TextRenderer.MeasureText(g, Text, Font);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, yaziBoyutu.Width, Height), yazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            if (ekYazi.Length > 0)
            {
                Rectangle ekAlan = new Rectangle(x + yaziBoyutu.Width + Tema.Olcekle(this, 2), 0, Width - x - yaziBoyutu.Width, Height);
                TextRenderer.DrawText(g, ekYazi, Font, ekAlan, Tema.MetinSoluk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
