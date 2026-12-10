using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class AramaKutusu : Control
    {
        private readonly TextBox kutu = new TextBox();

        public event EventHandler MetinDegisti;
        public event EventHandler AramaIstendi;

        public AramaKutusu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.IBeam;

            kutu.BorderStyle = BorderStyle.None;
            kutu.BackColor = Color.White;
            kutu.ForeColor = Tema.MetinBirincil;
            kutu.Font = new Font("Segoe UI", 11f);
            kutu.TextChanged += (s, e) => MetinDegisti?.Invoke(this, EventArgs.Empty);
            kutu.KeyDown += Kutu_KeyDown;
            kutu.GotFocus += (s, e) => Invalidate();
            kutu.LostFocus += (s, e) => Invalidate();
            Controls.Add(kutu);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Metin
        {
            get { return kutu.Text; }
            set { kutu.Text = value ?? ""; }
        }

        [DefaultValue("")]
        public string IpucuMetni
        {
            get { return kutu.PlaceholderText; }
            set { kutu.PlaceholderText = value ?? ""; }
        }

        [DefaultValue(32767)]
        public int EnFazlaUzunluk
        {
            get { return kutu.MaxLength; }
            set { kutu.MaxLength = value; }
        }

        public void Odaklan()
        {
            kutu.Focus();
            kutu.SelectAll();
        }

        private void Kutu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AramaIstendi?.Invoke(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape && kutu.TextLength > 0)
            {
                e.SuppressKeyPress = true;
                kutu.Clear();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            kutu.Focus();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int sol = Tema.Olcekle(this, 38);
            int sag = Tema.Olcekle(this, 10);
            kutu.Location = new Point(sol, (Height - kutu.Height) / 2);
            kutu.Width = Math.Max(10, Width - sol - sag);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool odakta = kutu.Focused;
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 6)))
            using (SolidBrush firca = new SolidBrush(Color.White))
            using (Pen kalem = new Pen(Color.FromArgb(222, 222, 222)))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            int radius = Tema.Olcekle(this, 6);
            using (SolidBrush cizgi = new SolidBrush(odakta ? Tema.Vurgu : Color.FromArgb(150, 150, 150)))
            {
                int kalinlik = odakta ? Tema.Olcekle(this, 2) : 1;
                g.FillRectangle(cizgi, radius, Height - kalinlik - 1, Width - radius * 2, kalinlik);
            }

            Rectangle ikonAlani = new Rectangle(0, 0, Tema.Olcekle(this, 38), Height);
            TextRenderer.DrawText(g, "", Tema.IkonFontu(11f), ikonAlani, odakta ? Tema.Vurgu : Tema.MetinIkincil,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
