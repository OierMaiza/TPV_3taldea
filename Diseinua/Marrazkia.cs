using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace TPV.Diseinua
{
    internal static class Marrazkia
    {
        public static GraphicsPath Borobildua(RectangleF r, float erradioa)
        {
            var bidea = new GraphicsPath();
            float d = Math.Min(erradioa * 2f, Math.Min(r.Width, r.Height));
            if (d <= 1f)
            {
                bidea.AddRectangle(r);
                return bidea;
            }
            bidea.AddArc(r.X, r.Y, d, d, 180, 90);
            bidea.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            bidea.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            bidea.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            bidea.CloseFigure();
            return bidea;
        }

        public static void Prestatu(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        /// <summary>Laukizuzen borobildua betegarri eta ertzarekin (ertza barrualdean marrazten da).</summary>
        public static void Laukia(Graphics g, RectangleF r, float erradioa, Color betegarria, Color? ertza = null, float ertzLodiera = 0f)
        {
            if (ertza.HasValue && ertzLodiera > 0f)
            {
                float erdia = ertzLodiera / 2f;
                r = RectangleF.FromLTRB(r.Left + erdia, r.Top + erdia, r.Right - erdia, r.Bottom - erdia);
                erradioa = Math.Max(0f, erradioa - erdia);
            }
            using var bidea = Borobildua(r, erradioa);
            if (betegarria.A > 0)
            {
                using var brotxa = new SolidBrush(betegarria);
                g.FillPath(brotxa, bidea);
            }
            if (ertza.HasValue && ertzLodiera > 0f)
            {
                using var arkatza = new Pen(ertza.Value, ertzLodiera);
                g.DrawPath(arkatza, bidea);
            }
        }

        public static void Testua(Graphics g, string testua, Font letra, Color kolorea, RectangleF r,
            StringAlignment horizontala = StringAlignment.Center, StringAlignment bertikala = StringAlignment.Center, bool lerroBakarra = true)
        {
            using var formatua = new StringFormat
            {
                Alignment = horizontala,
                LineAlignment = bertikala,
                Trimming = StringTrimming.EllipsisCharacter
            };
            if (lerroBakarra)
                formatua.FormatFlags |= StringFormatFlags.NoWrap;
            using var brotxa = new SolidBrush(kolorea);
            g.DrawString(testua, letra, brotxa, r, formatua);
        }
    }
}
