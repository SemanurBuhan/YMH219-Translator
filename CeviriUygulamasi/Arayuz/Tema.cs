using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace CeviriUygulamasi.Arayuz
{
    public static class Tema
    {
        public static readonly Color Arkaplan = Color.FromArgb(243, 243, 243);
        public static readonly Color Icerik = Color.FromArgb(249, 249, 249);
        public static readonly Color Kart = Color.White;
        public static readonly Color KartKenar = Color.FromArgb(229, 229, 229);
        public static readonly Color Vurgu = Color.FromArgb(0, 103, 192);
        public static readonly Color VurguAcik = Color.FromArgb(229, 241, 251);
        public static readonly Color Basari = Color.FromArgb(15, 123, 15);
        public static readonly Color Tehlike = Color.FromArgb(196, 43, 28);
        public static readonly Color Uyari = Color.FromArgb(157, 93, 0);
        public static readonly Color MetinBirincil = Color.FromArgb(26, 26, 26);
        public static readonly Color MetinIkincil = Color.FromArgb(96, 96, 96);
        public static readonly Color MetinSoluk = Color.FromArgb(138, 138, 138);

        private static readonly Dictionary<float, Font> ikonFontlari = new Dictionary<float, Font>();
        private static string ikonAilesi;

        public static string IkonAilesi
        {
            get
            {
                if (ikonAilesi == null)
                {
                    using (InstalledFontCollection yukluFontlar = new InstalledFontCollection())
                    {
                        bool fluentVar = yukluFontlar.Families.Any(f => f.Name == "Segoe Fluent Icons");
                        ikonAilesi = fluentVar ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";
                    }
                }
                return ikonAilesi;
            }
        }

        public static Font IkonFontu(float boyut)
        {
            Font yazi;
            if (!ikonFontlari.TryGetValue(boyut, out yazi))
            {
                yazi = new Font(IkonAilesi, boyut);
                ikonFontlari[boyut] = yazi;
            }
            return yazi;
        }

        public static int Olcekle(Control kontrol, int piksel)
        {
            return (int)Math.Round(piksel * kontrol.DeviceDpi / 96f);
        }

        public static GraphicsPath YuvarlakDikdortgen(RectangleF alan, float yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            float cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            if (cap <= 0)
            {
                yol.AddRectangle(alan);
                return yol;
            }

            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void TabloyuSusle(DataGridView tablo)
        {
            tablo.BorderStyle = BorderStyle.None;
            tablo.BackgroundColor = Kart;
            tablo.GridColor = Color.FromArgb(235, 235, 235);
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersHeight = Olcekle(tablo, 34);
            tablo.RowTemplate.Height = Olcekle(tablo, 30);

            DataGridViewCellStyle baslikStili = tablo.ColumnHeadersDefaultCellStyle;
            baslikStili.BackColor = Kart;
            baslikStili.ForeColor = MetinIkincil;
            baslikStili.SelectionBackColor = Kart;
            baslikStili.SelectionForeColor = MetinIkincil;
            baslikStili.Font = new Font("Segoe UI Semibold", 9f);
            baslikStili.Padding = new Padding(6, 0, 6, 0);

            DataGridViewCellStyle hucreStili = tablo.DefaultCellStyle;
            hucreStili.BackColor = Kart;
            hucreStili.ForeColor = MetinBirincil;
            hucreStili.SelectionBackColor = VurguAcik;
            hucreStili.SelectionForeColor = MetinBirincil;
            hucreStili.Padding = new Padding(6, 0, 6, 0);

            DataGridViewCellStyle satirBasligi = tablo.RowHeadersDefaultCellStyle;
            satirBasligi.BackColor = Kart;
            satirBasligi.ForeColor = MetinIkincil;
            satirBasligi.SelectionBackColor = Kart;
            satirBasligi.SelectionForeColor = MetinIkincil;
            satirBasligi.Font = new Font("Segoe UI Semibold", 9f);
            tablo.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
    }
}
