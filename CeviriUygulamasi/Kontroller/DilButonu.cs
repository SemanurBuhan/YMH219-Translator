using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class DilButonu : Control
    {
        private string dilAdi = "Dil seçin";
        private string dilKodu = "";
        private string ustYazi = "";
        private bool uzerinde;
        private bool basili;

        public DilButonu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        [DefaultValue("Dil seçin")]
        public string DilAdi
        {
            get { return dilAdi; }
            set
            {
                dilAdi = value ?? "";
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string DilKodu
        {
            get { return dilKodu; }
            set
            {
                dilKodu = value ?? "";
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string UstYazi
        {
            get { return ustYazi; }
            set
            {
                ustYazi = value ?? "";
                Invalidate();
            }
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
            Focus();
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
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Down)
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

            Color dolgu = basili ? Color.FromArgb(238, 238, 238) : uzerinde ? Color.FromArgb(246, 246, 246) : Color.White;
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 8)))
            using (SolidBrush firca = new SolidBrush(dolgu))
            using (Pen kalem = new Pen(Focused && ShowFocusCues ? Tema.Vurgu : Color.FromArgb(222, 222, 222)))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            int bosluk = Tema.Olcekle(this, 8);
            int rozetCapi = Height - Tema.Olcekle(this, 16);
            Rectangle rozet = new Rectangle(bosluk, (Height - rozetCapi) / 2, rozetCapi, rozetCapi);
            using (SolidBrush firca = new SolidBrush(Tema.Vurgu))
            {
                g.FillEllipse(firca, rozet);
            }
            using (Font rozetYazisi = new Font("Segoe UI Semibold", 8f))
            {
                TextRenderer.DrawText(g, dilKodu, rozetYazisi, rozet, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            int okGenisligi = Tema.Olcekle(this, 28);
            int yaziX = rozet.Right + Tema.Olcekle(this, 10);
            int yaziGenisligi = Width - yaziX - okGenisligi;
            using (Font adYazisi = new Font("Segoe UI Semibold", 10.5f))
            {
                if (ustYazi.Length > 0)
                {
                    using (Font ustYazisi = new Font("Segoe UI", 7.5f))
                    {
                        Rectangle ustAlan = new Rectangle(yaziX, Tema.Olcekle(this, 5), yaziGenisligi, Height / 2 - Tema.Olcekle(this, 4));
                        TextRenderer.DrawText(g, ustYazi, ustYazisi, ustAlan, Tema.MetinSoluk, TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
                    }
                    Rectangle adAlan = new Rectangle(yaziX, Height / 2 - Tema.Olcekle(this, 2), yaziGenisligi, Height / 2);
                    TextRenderer.DrawText(g, dilAdi, adYazisi, adAlan, Tema.MetinBirincil, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
                }
                else
                {
                    Rectangle adAlan = new Rectangle(yaziX, 0, yaziGenisligi, Height);
                    TextRenderer.DrawText(g, dilAdi, adYazisi, adAlan, Tema.MetinBirincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }

            Rectangle okAlani = new Rectangle(Width - okGenisligi, 0, okGenisligi - Tema.Olcekle(this, 6), Height);
            TextRenderer.DrawText(g, "", Tema.IkonFontu(8f), okAlani, Tema.MetinIkincil,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
