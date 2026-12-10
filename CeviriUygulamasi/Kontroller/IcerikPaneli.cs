using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CeviriUygulamasi.Arayuz;

namespace CeviriUygulamasi.Kontroller
{
    public class IcerikPaneli : Panel
    {
        public IcerikPaneli()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Tema.Icerik;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Tema.Arkaplan);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int yaricap = Tema.Olcekle(this, 8);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width + yaricap * 2, Height + yaricap * 2);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, yaricap))
            using (SolidBrush firca = new SolidBrush(BackColor))
            using (Pen kalem = new Pen(Tema.KartKenar))
            {
                e.Graphics.FillPath(firca, yol);
                e.Graphics.DrawPath(kalem, yol);
            }
        }
    }
}
