using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Testu-etiketa eskalagarria: tamaina pixeletan, formak pantailaren arabera aldatzen du.</summary>
    public class TestuKontrola : OinarriKontrola
    {
        private Font? _letra;
        private float _tamaina = 16f;
        private string _testua = string.Empty;

        public TestuKontrola()
        {
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        public LetraMota Mota { get; set; } = LetraMota.Testua;
        public bool Lodia { get; set; }
        public Color Kolorea { get; set; } = Koloreak.TestuNagusia;
        public StringAlignment Lerrokatzea { get; set; } = StringAlignment.Near;
        public bool LerroAnitz { get; set; }

        /// <summary>Aurrean marrazten den ikonoa (Segoe MDL2), aukerakoa.</summary>
        public string? Ikonoa { get; set; }

        public float Tamaina
        {
            get => _tamaina;
            set { _tamaina = value; Invalidate(); }
        }

        public string Testua
        {
            get => _testua;
            set { _testua = value ?? string.Empty; AccessibleName = _testua; Invalidate(); }
        }

        protected override void Marraztu(Graphics g)
        {
            var letra = LetraEguneratu(ref _letra, Mota, _tamaina, Lodia);
            var r = new RectangleF(0, 0, Width, Height);

            if (!string.IsNullOrEmpty(Ikonoa))
            {
                using var ikLetra = Letrak.Sortu(LetraMota.Ikonoa, _tamaina * 1.05f, false);
                var testuZabalera = g.MeasureString(_testua, letra).Width;
                float ikZabalera = _tamaina * 1.6f;
                float guztira = ikZabalera + testuZabalera;
                float x = Lerrokatzea switch
                {
                    StringAlignment.Far => Width - guztira,
                    StringAlignment.Center => (Width - guztira) / 2f,
                    _ => 0f
                };
                Marrazkia.Testua(g, Ikonoa, ikLetra, Kolorea, new RectangleF(x, 0, ikZabalera, Height), StringAlignment.Near);
                Marrazkia.Testua(g, _testua, letra, Kolorea, new RectangleF(x + ikZabalera, 0, Width - x - ikZabalera, Height), StringAlignment.Near);
                return;
            }

            Marrazkia.Testua(g, _testua, letra, Kolorea, r, Lerrokatzea,
                LerroAnitz ? StringAlignment.Near : StringAlignment.Center, !LerroAnitz);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _letra?.Dispose();
            base.Dispose(disposing);
        }
    }
}
