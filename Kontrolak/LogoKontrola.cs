using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Kikara logoa: kikara ikonoa + "Kikara" (Fraunces) + "kafetegia". Altueraren arabera eskalatzen da.</summary>
    public class LogoKontrola : OinarriKontrola
    {
        private Font? _izena, _azpia;

        public Color Kolorea { get; set; } = Koloreak.TestuNagusia;
        public Color IkonoKolorea { get; set; } = Koloreak.Azentua;
        public Color AzpiKolorea { get; set; } = Koloreak.TestuBigarrena;

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float h = Height;
            float ik = h * 0.75f;
            KikaraMarraztu(g, new RectangleF(0, (h - ik) / 2f, ik, ik));

            var izenLetra = LetraEguneratu(ref _izena, LetraMota.Titulua, h * 0.72f, true);
            float x = ik + h * 0.22f;
            float izenZabalera = g.MeasureString("Kikara", izenLetra).Width;
            Marrazkia.Testua(g, "Kikara", izenLetra, Kolorea, new RectangleF(x, 0, izenZabalera + 4, h), StringAlignment.Near);
            Marrazkia.Testua(g, "kafetegia", LetraEguneratu(ref _azpia, LetraMota.Testua, h * 0.32f, false), AzpiKolorea,
                new RectangleF(x + izenZabalera, h * 0.08f, Math.Max(0, Width - x - izenZabalera), h), StringAlignment.Near);
        }

        private void KikaraMarraztu(Graphics g, RectangleF r)
        {
            float lodiera = Math.Max(1.5f, r.Width * 0.08f);
            using var p = new Pen(IkonoKolorea, lodiera) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
            float u = r.Width / 24f;
            // kikararen gorputza
            var gorputza = new RectangleF(r.X + 3 * u, r.Y + 8 * u, 14 * u, 13 * u);
            using (var bidea = Marrazkia.Borobildua(gorputza, 4 * u)) g.DrawPath(p, bidea);
            // heldulekua
            g.DrawArc(p, r.X + 14 * u, r.Y + 9 * u, 7 * u, 7 * u, -90, 180);
            // lurruna
            foreach (float x in new[] { 6f, 10f, 14f })
                g.DrawLine(p, r.X + x * u, r.Y + 2 * u, r.X + x * u, r.Y + 4 * u);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _izena?.Dispose(); _azpia?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
