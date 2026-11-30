using TPV.Diseinua;
using TPV.Modeloak;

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
            float erradioa = 24f * k;
            bool sakatuta = Sakatuta && Enabled;

            var fondoa = _hautatua || sakatuta ? Koloreak.Azalera : Koloreak.Zuria;
            var ertza = _hautatua ? Koloreak.Azentua : Koloreak.Ertza;
            Marrazkia.Laukia(g, new RectangleF(0, 0, Width, Height), erradioa, fondoa, ertza, (_hautatua ? 4f : 2f) * Math.Max(0.6f, k));

            // Edukia bertikalki zentratuta
            float abatarra = 96f * k;
            float izenAltuera = 34f * k;
            float adminAltuera = Langilea.Admin ? 24f * k : 0f;
            float tartea = 12f * k;
            float guztira = abatarra + tartea + izenAltuera + (Langilea.Admin ? tartea * 0.6f + adminAltuera : 0f);
            float y = (Height - guztira) / 2f;

            var abRect = new RectangleF((Width - abatarra) / 2f, y, abatarra, abatarra);
            using (var b = new SolidBrush(_hautatua ? Koloreak.Azentua : Koloreak.Azalera))
                g.FillEllipse(b, abRect);
            Marrazkia.Testua(g, Langilea.Iniziala, LetraEguneratu(ref _inizialLetra, LetraMota.Titulua, 44f * k, true),
                _hautatua ? Koloreak.Zuria : Koloreak.Azentua, abRect);
            y += abatarra + tartea;

            Marrazkia.Testua(g, Langilea.Izena, LetraEguneratu(ref _izenLetra, LetraMota.Testua, 26f * k, true),
                Koloreak.TestuNagusia, new RectangleF(8, y, Width - 16, izenAltuera));
            y += izenAltuera;

            if (Langilea.Admin)
            {
                y += tartea * 0.6f;
                var letra = LetraEguneratu(ref _adminLetra, LetraMota.Testua, 13f * k, true);
                const string testua = "Administratzailea";
                float zabalera = g.MeasureString(testua, letra).Width + 20f * k;
                var r = new RectangleF((Width - zabalera) / 2f, y, zabalera, adminAltuera);
                Marrazkia.Laukia(g, r, r.Height / 2f, Koloreak.TestuNagusia);
                Marrazkia.Testua(g, testua, letra, Koloreak.Fondoa, r);
            }

            if (_hautatua)
            {
                float d = 40f * k;
                var r = new RectangleF(Width - d - 16f * k, 16f * k, d, d);
                using (var b = new SolidBrush(Koloreak.Azentua)) g.FillEllipse(b, r);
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
