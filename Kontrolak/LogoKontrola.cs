using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>
    /// Kikara logoa (estilo-gida V2, behin-behinekoa): zirkulu bat "Kikara" testuarekin (Fraunces Bold)
    /// eta ondoan "kafetegia". Altueraren arabera eskalatzen da.
    /// Hondo argian: zirkulua Espresso eta testua Krema. Hondo ilunean (goiko barra): alderantziz.
    /// </summary>
    public class LogoKontrola : OinarriKontrola
    {
        private Font? _izena, _azpia;

        /// <summary>Zirkuluaren kolorea.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Kolorea { get; set; } = Koloreak.Espresso;
        /// <summary>Zirkulu barruko "Kikara" testuaren kolorea.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color IkonoKolorea { get; set; } = Koloreak.Krema;
        /// <summary>"kafetegia" testuaren kolorea.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color AzpiKolorea { get; set; } = Koloreak.Espresso;

        public LogoKontrola()
        {
            AccessibleName = "Kikara kafetegia";
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float h = Height;
            var zirkulua = new RectangleF(0, 0, h, h);
            using (var b = new SolidBrush(Kolorea)) g.FillEllipse(b, zirkulua);

            var izenLetra = LetraEguneratu(ref _izena, LetraMota.Titulua, h * 0.23f, true);
            Marrazkia.Testua(g, "Kikara", izenLetra, IkonoKolorea, zirkulua);

            float x = h + h * 0.24f;
            Marrazkia.Testua(g, "kafetegia", LetraEguneratu(ref _azpia, LetraMota.Azpititulua, h * 0.42f, true), AzpiKolorea,
                new RectangleF(x, 0, Math.Max(0, Width - x), h), StringAlignment.Near);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _izena?.Dispose(); _azpia?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
