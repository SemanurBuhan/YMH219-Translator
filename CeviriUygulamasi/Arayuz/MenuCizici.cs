using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CeviriUygulamasi.Arayuz
{
    public class MenuCizici : ToolStripProfessionalRenderer
    {
        public MenuCizici() : base(new MenuRenkleri())
        {
            RoundedEdges = true;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF alan = new RectangleF(4, 1, e.Item.Width - 8, e.Item.Height - 2);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, 4))
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(240, 240, 240)))
            {
                e.Graphics.FillPath(firca, yol);
            }
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int yukseklik = e.Item.Height / 2;
            RectangleF cubuk = new RectangleF(6, (e.Item.Height - yukseklik) / 2f, 3, yukseklik);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(cubuk, 1.5f))
            using (SolidBrush firca = new SolidBrush(Tema.Vurgu))
            {
                e.Graphics.FillPath(firca, yol);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (!e.Item.Enabled)
            {
                e.TextColor = Tema.MetinSoluk;
            }
            else if (e.Item is ToolStripMenuItem menuOgesi && menuOgesi.Checked)
            {
                e.TextColor = Tema.Vurgu;
            }
            else
            {
                e.TextColor = Tema.MetinBirincil;
            }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Tema.MetinIkincil;
            base.OnRenderArrow(e);
        }

        private class MenuRenkleri : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color MenuBorder => Color.FromArgb(218, 218, 218);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(240, 240, 240);
            public override Color SeparatorDark => Color.FromArgb(232, 232, 232);
            public override Color SeparatorLight => Color.White;
        }
    }
}
