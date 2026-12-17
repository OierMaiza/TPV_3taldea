using System.ComponentModel;
using TPV.Diseinua;
using TPV.Modeloak;
using TPV.DTO;

namespace TPV.Kontrolak
{
    /// <summary>Figmako "Langile txartela" osagaia: abatarra + izena + (aukeran) Administratzailea etiketa.</summary>
    public class LangileTxartela : BotoiKontrola
    {
        private Font? _inizialLetra, _izenLetra, _adminLetra, _ikonoLetra;
        private bool _hautatua;

        public LangileTxartela(LangileaDto langilea)
        {
            Langilea = langilea;
            AccessibleName = langilea.Izena;
        }

        public LangileaDto Langilea { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Hautatua
        {
            get => _hautatua;
            set { _hautatua = value; Invalidate(); }
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            // Figmako jatorrizko tamaina: 300 × 212
            float k = Math.Min(Width / 300f, Height / 212f);
            float erradioa = 12f * k; // gida: txartelak 12 px
            bool sakatuta = Sakatuta && Enabled;

            // Gida: txartelak Oloa; sakatuta Harea. Hautatua: Kanela ertz lodia + ✓ ikonoa (kolorea ez doa bakarrik).
            var fondoa = sakatuta ? Koloreak.Harea : Koloreak.Oloa;
            var ertza = _hautatua ? Koloreak.Kanela : Koloreak.Harea;
            Marrazkia.Laukia(g, new RectangleF(0, 0, Width, Height), erradioa, fondoa, ertza, (_hautatua ? 4f : 2f) * Math.Max(0.6f, k));

            // Edukia bertikalki zentratuta
            float abatarra = 96f * k;
            float izenAltuera = 34f * k;
            float adminAltuera = Langilea.Admin ? 28f * k : 0f;
            float tartea = 12f * k;
            float guztira = abatarra + tartea + izenAltuera + (Langilea.Admin ? tartea * 0.6f + adminAltuera : 0f);
            float y = (Height - guztira) / 2f;

            var abRect = new RectangleF((Width - abatarra) / 2f, y, abatarra, abatarra);
            using (var b = new SolidBrush(_hautatua ? Koloreak.Kanela : Koloreak.Krema))
                g.FillEllipse(b, abRect);
            Marrazkia.Testua(g, Langilea.Iniziala, LetraEguneratu(ref _inizialLetra, LetraMota.Titulua, 44f * k, true),
                _hautatua ? Koloreak.Zuria : Koloreak.Kanela, abRect);
            y += abatarra + tartea;

            Marrazkia.Testua(g, Langilea.Izena, LetraEguneratu(ref _izenLetra, LetraMota.Testua, 26f * k, true),
                Koloreak.Espresso, new RectangleF(8, y, Width - 16, izenAltuera));
            y += izenAltuera;

            if (Langilea.Admin)
            {
                y += tartea * 0.6f;
                var letra = LetraEguneratu(ref _adminLetra, LetraMota.Testua, Letrak.GutxienekoTamaina * k, true); // gutxienez 14 px
                const string testua = "Administratzailea";
                float zabalera = g.MeasureString(testua, letra).Width + 20f * k;
                var r = new RectangleF((Width - zabalera) / 2f, y, zabalera, adminAltuera);
                Marrazkia.Laukia(g, r, r.Height / 2f, Koloreak.Espresso);
                Marrazkia.Testua(g, testua, letra, Koloreak.Krema, r);
            }

            if (_hautatua)
            {
                float d = 40f * k;
                var r = new RectangleF(Width - d - 16f * k, 16f * k, d, d);
                using (var b = new SolidBrush(Koloreak.Kanela)) g.FillEllipse(b, r);
                Marrazkia.Testua(g, Letrak.IkOndo, LetraEguneratu(ref _ikonoLetra, LetraMota.Ikonoa, 20f * k, false), Koloreak.Zuria, r);
            }

            FokuaMarraztu(g, erradioa);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inizialLetra?.Dispose(); _izenLetra?.Dispose(); _adminLetra?.Dispose(); _ikonoLetra?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
