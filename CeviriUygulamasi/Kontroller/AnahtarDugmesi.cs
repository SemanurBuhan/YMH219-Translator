using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class AnahtarDugmesi : Control
    {
        private bool secili;

        public event EventHandler CheckedChanged;

        public AnahtarDugmesi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        [DefaultValue(false)]
        public bool Checked
        {
            get { return secili; }
            set
            {
                if (secili == value)
                {
                    return;
                }
                secili = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Focus();
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space)
            {
                Checked = !Checked;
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

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int genislik = Tema.Olcekle(this, 40);
            int yukseklik = Tema.Olcekle(this, 20);
            RectangleF ray = new RectangleF(1, (Height - yukseklik) / 2f, genislik, yukseklik);

            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(ray, yukseklik / 2f))
            {
                if (secili)
                {
                    using (SolidBrush firca = new SolidBrush(Enabled ? Tema.Vurgu : Color.FromArgb(190, 190, 190)))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                else
                {
                    using (SolidBrush firca = new SolidBrush(Color.FromArgb(250, 250, 250)))
                    using (Pen kalem = new Pen(Color.FromArgb(133, 133, 133)))
                    {
                        g.FillPath(firca, yol);
                        g.DrawPath(kalem, yol);
                    }
                }
            }

            float topCapi = yukseklik - Tema.Olcekle(this, 8);
            float topX = secili ? ray.Right - topCapi - Tema.Olcekle(this, 4) : ray.X + Tema.Olcekle(this, 4);
            float topY = ray.Y + (yukseklik - topCapi) / 2f;
            using (SolidBrush firca = new SolidBrush(secili ? Color.White : Color.FromArgb(90, 90, 90)))
            {
                g.FillEllipse(firca, topX, topY, topCapi, topCapi);
            }

            Rectangle yaziAlani = new Rectangle(genislik + Tema.Olcekle(this, 10), 0, Width - genislik - Tema.Olcekle(this, 10), Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, Enabled ? Tema.MetinBirincil : Tema.MetinSoluk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(g, new Rectangle(0, 0, Width, Height));
            }
        }
    }
}
