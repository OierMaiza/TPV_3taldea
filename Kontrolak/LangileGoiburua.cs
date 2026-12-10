using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>PIN panelaren goiburua: abatarra + izena + azpititulua, horizontalki zentratuta.</summary>
    public class LangileGoiburua : OinarriKontrola
    {
        private Font? _inizial, _izen, _azpi;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Izena { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Azpititulua { get; set; } = "Sartu zure 4 digituko PIN-a";

        public void Ezarri(string izena, string azpititulua)
        {
            Izena = izena;
            Azpititulua = azpititulua;
            AccessibleName = $"{izena}. {azpititulua}";
            Invalidate();
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float h = Height;
            float ab = h * 0.9f;
            var izenLetra = LetraEguneratu(ref _izen, LetraMota.Azpititulua, h * 0.45f, true);
            var azpiLetra = LetraEguneratu(ref _azpi, LetraMota.Testua, h * 0.23f, false);
            float testuZabalera = Math.Max(g.MeasureString(Izena, izenLetra).Width, g.MeasureString(Azpititulua, azpiLetra).Width);
            float tartea = h * 0.25f;
            float guztira = Math.Min(Width, ab + tartea + testuZabalera);
            float x = (Width - guztira) / 2f;

            var abRect = new RectangleF(x, (h - ab) / 2f, ab, ab);
            using (var b = new SolidBrush(Koloreak.Kanela)) g.FillEllipse(b, abRect);
            string iniziala = string.IsNullOrEmpty(Izena) ? "?" : Izena[0].ToString().ToUpperInvariant();
            Marrazkia.Testua(g, iniziala, LetraEguneratu(ref _inizial, LetraMota.Titulua, ab * 0.46f, true), Koloreak.Zuria, abRect);

            float tx = x + ab + tartea;
            float tw = Width - tx;
            Marrazkia.Testua(g, Izena, izenLetra, Koloreak.Espresso, new RectangleF(tx, 0, tw, h * 0.58f), StringAlignment.Near, StringAlignment.Far);
            Marrazkia.Testua(g, Azpititulua, azpiLetra, Koloreak.Txigortua, new RectangleF(tx, h * 0.6f, tw, h * 0.4f), StringAlignment.Near, StringAlignment.Near);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _inizial?.Dispose(); _izen?.Dispose(); _azpi?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
