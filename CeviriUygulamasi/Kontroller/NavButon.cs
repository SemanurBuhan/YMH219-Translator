using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class NavButon : Control
    {
        private string ikon = "";
        private bool secili;
        private bool uzerinde;

        public NavButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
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
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Arkaplan);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (secili || uzerinde)
            {
                Color zemin = secili ? Color.FromArgb(232, 232, 232) : Color.FromArgb(236, 236, 236);
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(new RectangleF(0, 0, Width - 1, Height - 1), Tema.Olcekle(this, 5)))
                using (SolidBrush firca = new SolidBrush(zemin))
                {
                    g.FillPath(firca, yol);
                }
            }

            if (secili)
            {
                int cizgiYukseklik = Tema.Olcekle(this, 16);
                RectangleF cizgi = new RectangleF(0, (Height - cizgiYukseklik) / 2f, Tema.Olcekle(this, 3), cizgiYukseklik);
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(cizgi, Tema.Olcekle(this, 2)))
                using (SolidBrush firca = new SolidBrush(Tema.Vurgu))
                {
                    g.FillPath(firca, yol);
                }
            }

            Rectangle ikonAlani = new Rectangle(Tema.Olcekle(this, 14), 0, Tema.Olcekle(this, 24), Height);
            TextRenderer.DrawText(g, ikon, Tema.IkonFontu(12f), ikonAlani, secili ? Tema.Vurgu : Tema.MetinBirincil,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);

            Rectangle yaziAlani = new Rectangle(Tema.Olcekle(this, 48), 0, Width - Tema.Olcekle(this, 52), Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, Tema.MetinBirincil, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }
    }
}
